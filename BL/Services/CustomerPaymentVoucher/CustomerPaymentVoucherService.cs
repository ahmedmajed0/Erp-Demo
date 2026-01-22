using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Services.Accounting.JournalEntry;
using BL.Services.Base;
using BL.Services.Customer;
using Common.Enumerations.CustomerPaymentVoucher;
using Common.Enumerations.Payment;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Customer;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.SupplierPaymentVoucher;
using Resources;
using Serilog;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.CustomerPaymentVoucher
{
    public class CustomerPaymentVoucherService : BaseService<TbCustomerPaymentVoucher, CustomerPaymentVoucherDto>, ICustomerPaymentVoucherService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly ISalesJournalService _salesJournalService;
        private readonly ISalesInvoiceFinancialService _salesInvoiceFinancialService;
        private readonly ICustomerTransactionService _customerTransactionService;


        public CustomerPaymentVoucherService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IClientService clientService,
            IOrganizationService organizationService,
            ISalesInvoiceFinancialService salesInvoiceFinancialService,
            ISalesJournalService salesJournalService,
            ICustomerTransactionService customerTransactionService)
            : base(unitOfWork.TableRepository<TbCustomerPaymentVoucher>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _clientService = clientService;
            _organizationService = organizationService;
            _salesInvoiceFinancialService = salesInvoiceFinancialService;
            _salesJournalService = salesJournalService;
            _customerTransactionService = customerTransactionService;
        }

        public async new Task<OperationResult> CreateAsync(CustomerPaymentVoucherDto dto)
        {
            try
            {
                // Basic validation
                if (dto.SalesInvoiceIds.Count == 0)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.AtLeastOneInvoiceRequired);

                if (dto.TotalAmount <= 0)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.PaymentAmountMustBeGreaterThanZero);

                //  Route based on payment type
                return dto.Type switch
                {
                    CustomerVoucherType.Receipt => await CreateCustomerReceiptAsync(dto),
                    CustomerVoucherType.Refund => await CreateRefundToCustomerAsync(dto),
                    _ => OperationResult.FailureResult("نوع السند غير صحيح")
                };
            }
            catch (Exception ex)
            {
                _logger.Error("Error in CreateAsync", ex);
                throw;
            }
        }

        // Customer pays you (against invoices)
        private async Task<OperationResult> CreateCustomerReceiptAsync(CustomerPaymentVoucherDto dto)
        {
            try
            {
                dto.Type = CustomerVoucherType.Receipt;  // because here the customer will pay to us

                await _unitOfWork.BeginTransactionAsync();

                //Step 1 Save the customer payment to get the voucherId
                dto.ReferenceCode = await GenerateNextReferenceCodeAsync();
                var entity = _mapper.MapModel<CustomerPaymentVoucherDto, TbCustomerPaymentVoucher>(dto);
                var result = await _unitOfWork.TableRepository<TbCustomerPaymentVoucher>().CreateAsync(entity);


                // --- Step 2: Extract invoice IDs from the DTO ---
                var requestedInvoiceIds = dto.SalesInvoiceIds.Distinct().ToList();

                var validInvoices = await _unitOfWork.TableRepository<TbSalesInvoice>()
                    .GetAsync(inv => requestedInvoiceIds.Contains(inv.Id) && inv.PaymentStatus != PaymentStatus.FullyPaid);

                // --- Step 4: Data Integrity Check (Security Step) ---
                // We compare the number of invoices retrieved from the database 
                // with the number we requested.
                // If the counts differ, it means at least one invoice is either 
                // already paid or doesn't exist.
                if (validInvoices.Count() != requestedInvoiceIds.Count())
                    throw new BusinessException(NotifiAndAlertsResources.InvoicesNotFoundOrFullyPaid);


                var orderedInvoices = dto.PayOldFirst
                    ? validInvoices.OrderBy(a => a.IssueDate).ToList()
                    : validInvoices.OrderByDescending(a => a.IssueDate).ToList();

                List<TbCustomerPaymentVoucherItem> voucherItems = new List<TbCustomerPaymentVoucherItem>();
                decimal voucherTotalAmount = dto.TotalAmount;
                foreach (var invoice in orderedInvoices)
                {
                    if (voucherTotalAmount == 0)
                        break;

                    var invoiceRemainingToPay = invoice.NetTotal - (await _salesInvoiceFinancialService.CalculateTotalPaidAmountAsync(invoice.Id));

                    //if the invoice fully paid continue
                    if (invoiceRemainingToPay <= 0)
                        continue;

                    // Calculate how much to pay for this invoice
                    decimal paidAmount = Math.Min(voucherTotalAmount, invoiceRemainingToPay);

                    // Upade the values
                    voucherTotalAmount -= paidAmount;
                    invoice.RemainingAmountToPay = invoiceRemainingToPay - paidAmount;

                    // Update payment status if fully paid
                    if (invoice.RemainingAmountToPay == 0)
                        invoice.PaymentStatus = PaymentStatus.FullyPaid;
                    else
                        invoice.PaymentStatus = PaymentStatus.PartiallyPaid;

                    await _unitOfWork.TableRepository<TbSalesInvoice>().UpdateAsync(invoice);

                    voucherItems.Add(new TbCustomerPaymentVoucherItem
                    {
                        VoucherId = result.Id,
                        SalesInvoiceId = invoice.Id,
                        PaidAmount = paidAmount,
                    });

                }

                if (voucherTotalAmount > 0)
                    throw new BusinessException(NotifiAndAlertsResources.VoucherAmountNotFullyAllocated);

                await _unitOfWork.TableRepository<TbCustomerPaymentVoucherItem>().AddRangeAsync(voucherItems);

                var journalResult = await _salesJournalService.CreateCustomerReceiptEntryAsync(result.Id);

                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return journalResult;
                }

                var transactionResult = await _customerTransactionService.RecordPaymentTransactionAsync(result.Id);

                if (!transactionResult.Success)
                {
                    _unitOfWork.Rollback();
                    return transactionResult;
                }

                

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();

            }
            catch (BusinessException ex)
            {
                // هنا بنعالج أخطاء العمل المتوقعة
                _unitOfWork.Rollback();
                _logger.Error($"A business rule was violated during payment voucher creation: {ex.UserMessage}");
                return OperationResult.FailureResult(ex.UserMessage);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error creating payment voucher", ex);
                throw;
            }
        }

        // You refund/pay the customer (credit notes, refunds)
        private async Task<OperationResult> CreateRefundToCustomerAsync(CustomerPaymentVoucherDto dto)
        {
            try
            {
                dto.Type = CustomerVoucherType.Refund; //We will pay for the customer here

                await _unitOfWork.BeginTransactionAsync();

                //Step 1 Save the supplier payment to get the voucherId
                dto.ReferenceCode = await GenerateNextReferenceCodeAsync(ReferenceCodePrefixes.CustomerReceiptVoucher);
                var entity = _mapper.MapModel<CustomerPaymentVoucherDto, TbCustomerPaymentVoucher>(dto);
                var result = await _unitOfWork.TableRepository<TbCustomerPaymentVoucher>().CreateAsync(entity);


                // --- Step 2: Extract invoice IDs from the DTO ---
                var requestedInvoiceIds = dto.SalesInvoiceIds.Distinct().ToList();

                var validInvoices = await _unitOfWork.TableRepository<TbSalesInvoice>()
                    .GetAsync(inv => requestedInvoiceIds.Contains(inv.Id));

                // --- Step 4: Data Integrity Check (Security Step) ---
                // already paid or doesn't exist.
                if (validInvoices.Count() != requestedInvoiceIds.Count())
                    throw new BusinessException(NotifiAndAlertsResources.InvoicesNotFoundOrFullyPaid);


                var orderedInvoices = dto.PayOldFirst
                    ? validInvoices.OrderBy(a => a.IssueDate).ToList()
                    : validInvoices.OrderByDescending(a => a.IssueDate).ToList();

                List<TbCustomerPaymentVoucherItem> voucherItems = new List<TbCustomerPaymentVoucherItem>();
                foreach (var invoice in orderedInvoices)
                {

                    voucherItems.Add(new TbCustomerPaymentVoucherItem
                    {
                        VoucherId = result.Id,
                        SalesInvoiceId = invoice.Id,
                        PaidAmount = dto.TotalAmount,
                    });

                }

                await _unitOfWork.TableRepository<TbCustomerPaymentVoucherItem>().AddRangeAsync(voucherItems);

                var journalResult = await _salesJournalService.CreateRefundToCustomerEntryAsync(result.Id);

                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return journalResult;
                }

                var transactionResult = await _customerTransactionService.RecordRefundTransactionAsync(result.Id);

                if (!transactionResult.Success)
                {
                    _unitOfWork.Rollback();
                    return transactionResult;
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(result.Id);

            }
            catch (BusinessException ex)
            {
                // هنا بنعالج أخطاء العمل المتوقعة
                _unitOfWork.Rollback();
                _logger.Error($"A business rule was violated during payment voucher creation: {ex.UserMessage}");
                return OperationResult.FailureResult(ex.UserMessage);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error creating payment voucher", ex);
                throw;
            }
        }

        public async Task<string> GenerateNextReferenceCodeAsync(string? customPrefix = null)
        {
            var prefixCode = customPrefix ?? ReferenceCodePrefixes.CustomerPaymentVoucher;
            var prefix = $"{prefixCode}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbCustomerPaymentVoucher>()
                .GetAsync(a => a.ReferenceCode.StartsWith(prefix)))
                .OrderByDescending(t => t.CreatedDateUtc)
                .FirstOrDefault();

            int nextNumber = 1;
            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
            {
                var parts = existing.ReferenceCode.Split(ReferenceCodePrefixes.Separator);
                if (parts.Length >= 2 && int.TryParse(parts.Last(), out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"{prefixCode}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }
    }
}
