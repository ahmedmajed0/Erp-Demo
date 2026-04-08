using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.SupplierPayment;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Services.Base;
using Common.Enumerations.Payment;
using Common.Enumerations.ReferenceCodeCounter;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.SupplierPayment;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.SupplierPayments;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Purchase.SupplierPayment
{
    public class SupplierPaymentService : BaseService<TbSupplierPayment, SupplierPaymentDto>, ISupplierPaymentService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPurchaseJournalService _purchaseJournalService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;
        private readonly IPurchaseInvoiceFinancialService _purchaseInvoiceFinancialService;


        public SupplierPaymentService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IPurchaseJournalService purchaseJournalService,
            IReferenceCodeSequenceService referenceCodeSequenceService,
            IPurchaseInvoiceFinancialService purchaseInvoiceFinancialService)
            : base(unitOfWork.TableRepository<TbSupplierPayment>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _purchaseJournalService = purchaseJournalService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
            _purchaseInvoiceFinancialService = purchaseInvoiceFinancialService;
        }

        public async new Task<OperationResult> CreateAsync(SupplierPaymentDto dto)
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
                    _ => OperationResult.FailureResult(ErpResources.InvalidType)
                };
            }
            catch (Exception ex)
            {
                _logger.Error("Error in Supplier payment CreateAsync", ex);
                throw;
            }
        }

        private async Task<OperationResult> CreatePaymentAsync(SupplierPaymentDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //Step 1 Save the supplier payment to get the paymentId
                dto.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.SupplierPayment);
                var entity = _mapper.MapModel<SupplierPaymentDto, TbSupplierPayment>(dto);
                var result = await _unitOfWork.TableRepository<TbSupplierPayment>().CreateAsync(entity);


                // --- Step 2: Extract invoice IDs from the DTO ---
                var requestedInvoiceIds = dto.PurchaseInvoiceIds.Distinct().Where(a => a != Guid.Empty).ToList();

                // --- Step 2: Get Only the unpaid invoices---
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
                    ? validInvoices.OrderBy(a => a.DueDateUtc).ThenBy(a => a.ReferenceCode).ToList()
                    : validInvoices.OrderByDescending(a => a.DueDateUtc).ThenByDescending(a => a.ReferenceCode).ToList();

                List<TbSupplierPaymentItem> items = new List<TbSupplierPaymentItem>();
                decimal voucherTotalAmount = dto.TotalAmount;
                foreach (var invoice in orderedInvoices)
                {
                    if (voucherTotalAmount == 0)
                        break;

                    var invoiceRemainingToPay = invoice.NetTotal - await _purchaseInvoiceFinancialService.CalculateTotalPaidAmountAsync(invoice.Id);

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

                    items.Add(new TbSupplierPaymentItem
                    {
                        PaymentId = result.Id,
                        PurchaseInvoiceId = invoice.Id,
                        PaidAmount = paidAmount,
                    });

                }

                if (voucherTotalAmount > 0)
                    throw new BusinessException(NotifiAndAlertsResources.VoucherAmountNotFullyAllocated);

                await _unitOfWork.TableRepository<TbSupplierPaymentItem>().AddRangeAsync(items);

                var journalResult = await _purchaseJournalService.CreateSupplierPaymentEntryAsync(result.Id);

                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return journalResult;
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.PaymentSuccess);

            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error creating supplier payment", ex);
                throw;
            }
        }

        private async Task<OperationResult> CreateRefundAsync(SupplierPaymentDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                //Step 1 Save the supplier payment to get the voucherId
                dto.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.SupplierPayment);
                var entity = _mapper.MapModel<SupplierPaymentDto, TbSupplierPayment>(dto);
                var result = await _unitOfWork.TableRepository<TbSupplierPayment>().CreateAsync(entity);


                // --- Step 2: Extract invoice IDs from the DTO ---
                var requestedInvoiceIds = dto.PurchaseInvoiceIds.Distinct().Where(a => a != Guid.Empty).ToList();

                var validInvoices = await _unitOfWork.TableRepository<TbPurchaseInvoice>()
                    .GetAsync(inv => requestedInvoiceIds.Contains(inv.Id));

                // --- Step 4: Data Integrity Check (Security Step) ---
                // already paid or doesn't exist.
                if (validInvoices.Count() != requestedInvoiceIds.Count())
                    throw new BusinessException(NotifiAndAlertsResources.InvoicesNotFoundOrFullyPaid);


                var orderedInvoices = dto.PayOldFirst
                    ? validInvoices.OrderBy(a => a.IssueDateUtc).ToList()
                    : validInvoices.OrderByDescending(a => a.IssueDateUtc).ToList();

                List<TbSupplierPaymentItem> voucherItems = new List<TbSupplierPaymentItem>();
                foreach (var invoice in orderedInvoices)
                {
                    voucherItems.Add(new TbSupplierPaymentItem
                    {
                        PaymentId = result.Id,
                        PurchaseInvoiceId = invoice.Id,
                        PaidAmount = dto.TotalAmount,
                    });
                }

                await _unitOfWork.TableRepository<TbSupplierPaymentItem>().AddRangeAsync(voucherItems);

                var journalResult = await _purchaseJournalService.CreateRefundFromSupplierEntryAsync(result.Id);

                if (!journalResult.Success)
                {
                    _unitOfWork.Rollback();
                    return journalResult;
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(result.Id);

            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error creating payment voucher", ex);
                throw;
            }
        }
    }
}
