using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Contracts.Services.Tax;
using BL.Services.Base;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.StaticClasses;
using DAL.Contracts.Repositories;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using DocumentFormat.OpenXml.Office2010.Excel;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.SupplierPaymentVoucher;
using Domains.Entities.Tax;
using Domains.Views.SupplierPaymentVoucher;
using Resources;
using Serilog;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.Tax;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.SupplierPaymentVoucher
{
    public class SupplierPaymentVoucherService : BaseService<TbSupplierPaymentVoucher, SupplierPaymentVoucherDto>, ISupplierPaymentVoucherService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly IPurchaseJournalService _purchaseJournalService;
        private readonly IPurchaseInvoiceFinancialService _purchaseInvoiceFinancialService;
        private readonly ISupplierTransactionService _supplierTransactionService;


        public SupplierPaymentVoucherService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IClientService clientService,
            IOrganizationService organizationService,
            IPurchaseInvoiceFinancialService purchaseInvoiceFinancialService,
            IPurchaseJournalService purchaseJournalService,
            ISupplierTransactionService supplierTransactionService)
            : base(unitOfWork.TableRepository<TbSupplierPaymentVoucher>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _clientService = clientService;
            _organizationService = organizationService;
            _purchaseInvoiceFinancialService = purchaseInvoiceFinancialService;
            _purchaseJournalService = purchaseJournalService;
            _supplierTransactionService = supplierTransactionService;
        }

        public async new Task<OperationResult> CreateAsync(SupplierPaymentVoucherDto dto)
        {
            try
            {
                // Basic validation
                if (dto.PurchaseInvoiceIds.Count == 0)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.AtLeastOneInvoiceRequired);

                if (dto.TotalAmount <= 0)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.PaymentAmountMustBeGreaterThanZero);

                //  Route based on payment type
                return dto.Type switch
                {
                    PaymentType.Payment => await CreatePaymentAsync(dto),
                    PaymentType.Refund => await CreateRefundAsync(dto),
                    _ => OperationResult.FailureResult("نوع السند غير صحيح")
                };
            }
            catch (Exception ex)
            {
                _logger.Error("Error in CreateAsync", ex);
                throw;
            }
        }

        private async Task<OperationResult> CreatePaymentAsync(SupplierPaymentVoucherDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //Step 1 Save the supplier payment to get the voucherId
                dto.ReferenceCode = await GenerateNextReferenceCodeAsync();
                var entity = _mapper.MapModel<SupplierPaymentVoucherDto, TbSupplierPaymentVoucher>(dto);
                var result = await _unitOfWork.TableRepository<TbSupplierPaymentVoucher>().CreateAsync(entity);


                // --- Step 2: Extract invoice IDs from the DTO ---
                var requestedInvoiceIds = dto.PurchaseInvoiceIds.Distinct().ToList();

                var validInvoices = await _unitOfWork.TableRepository<TbPurchaseInvoice>()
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

                List<TbSupplierPaymentVoucherItem> voucherItems = new List<TbSupplierPaymentVoucherItem>();
                decimal voucherTotalAmount = dto.TotalAmount;
                foreach (var invoice in orderedInvoices)
                {
                    if (voucherTotalAmount == 0)
                        break;

                    var invoiceRemainingToPay = invoice.NetTotal - (await _purchaseInvoiceFinancialService.CalculateTotalPaidAmountAsync(invoice.Id));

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

                    await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(invoice);

                    voucherItems.Add(new TbSupplierPaymentVoucherItem
                    {
                        VoucherId = result.Id,
                        PurchaseInvoiceId = invoice.Id,
                        PaidAmount = paidAmount,
                    });

                }

                if (voucherTotalAmount > 0)
                    throw new BusinessException(NotifiAndAlertsResources.VoucherAmountNotFullyAllocated);

                await _unitOfWork.TableRepository<TbSupplierPaymentVoucherItem>().AddRangeAsync(voucherItems);

                var journalResult = await _purchaseJournalService.CreateSupplierPaymentEntryAsync(result.Id);

                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return journalResult;
                }

                var transactionResult = await _supplierTransactionService.RecordPaymentTransactionAsync(result.Id);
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

        private async Task<OperationResult> CreateRefundAsync(SupplierPaymentVoucherDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //Step 1 Save the supplier payment to get the voucherId
                dto.ReferenceCode = await GenerateNextReferenceCodeAsync(ReferenceCodePrefixes.SupplierReceiptVoucher);
                var entity = _mapper.MapModel<SupplierPaymentVoucherDto, TbSupplierPaymentVoucher>(dto);
                var result = await _unitOfWork.TableRepository<TbSupplierPaymentVoucher>().CreateAsync(entity);


                // --- Step 2: Extract invoice IDs from the DTO ---
                var requestedInvoiceIds = dto.PurchaseInvoiceIds.Distinct().ToList();

                var validInvoices = await _unitOfWork.TableRepository<TbPurchaseInvoice>()
                    .GetAsync(inv => requestedInvoiceIds.Contains(inv.Id));

                // --- Step 4: Data Integrity Check (Security Step) ---
                // already paid or doesn't exist.
                if (validInvoices.Count() != requestedInvoiceIds.Count())
                    throw new BusinessException(NotifiAndAlertsResources.InvoicesNotFoundOrFullyPaid);


                var orderedInvoices = dto.PayOldFirst
                    ? validInvoices.OrderBy(a => a.IssueDate).ToList()
                    : validInvoices.OrderByDescending(a => a.IssueDate).ToList();

                List<TbSupplierPaymentVoucherItem> voucherItems = new List<TbSupplierPaymentVoucherItem>();
                foreach (var invoice in orderedInvoices)
                {

                    voucherItems.Add(new TbSupplierPaymentVoucherItem
                    {
                        VoucherId = result.Id,
                        PurchaseInvoiceId = invoice.Id,
                        PaidAmount = dto.TotalAmount,
                    });

                }

                await _unitOfWork.TableRepository<TbSupplierPaymentVoucherItem>().AddRangeAsync(voucherItems);

                var journalResult = await _purchaseJournalService.CreateRefundFromSupplierEntryAsync(result.Id);

                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return journalResult;
                }

                var transactionResult = await _supplierTransactionService.RecordRefundTransactionAsync(result.Id);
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
            var prefixCode = customPrefix ?? ReferenceCodePrefixes.SupplierPaymentVoucher;
            var prefix = $"{prefixCode}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbSupplierPaymentVoucher>()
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
