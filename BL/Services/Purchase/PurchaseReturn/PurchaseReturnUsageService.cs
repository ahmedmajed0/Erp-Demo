using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Purchase.SupplierPayment;
using BL.Services.Base;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseReturn;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.SupplierPayments;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Purchase.PurchaseReturn
{
    public class PurchaseReturnUsageService : BaseService<TbPurchaseReturnUsage, PurchaseReturnUsageDto>, IPurchaseReturnUsageService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IRequestContextService _requestContext;
        private readonly ISupplierPaymentService _supplierPaymentVoucherService;
        private readonly IPurchaseInvoiceFinancialService _purchaseInvoiceFinancialService;



        public PurchaseReturnUsageService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext,
            ISupplierPaymentService supplierPaymentVoucherService,
            IPurchaseInvoiceFinancialService purchaseInvoiceFinancialService)
            : base(unitOfWork.TableRepository<TbPurchaseReturnUsage>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
            _supplierPaymentVoucherService = supplierPaymentVoucherService;
            _purchaseInvoiceFinancialService = purchaseInvoiceFinancialService;
        }

        public async Task<OperationResult> ApplyPurchaseReturnAsCreditAsync(ApplyPurchaseReturnAsCreditDto dto)
        {
            try
            {
                var purchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>().FindByIdAsync(dto.PurchaseReturnId);

                // Validation
                if (purchaseReturn.AvailableBalance < dto.CreditAmount)
                    return OperationResult.FailureResult(ErpResources.InsufficientBalance);


                //update available balance
                var totalUsedBalance = (await GetTotalUsedAmountByPurchaseReturnIdAsync(dto.PurchaseReturnId)) + dto.CreditAmount;
                purchaseReturn.AvailableBalance = purchaseReturn.NetTotal - totalUsedBalance;

                if (purchaseReturn.AvailableBalance < purchaseReturn.NetTotal && purchaseReturn.AvailableBalance > 0)
                    purchaseReturn.ReturnStatus = InvoiceReturnStatus.PartiallyUsed;
                else if (purchaseReturn.AvailableBalance == 0)
                    purchaseReturn.ReturnStatus = InvoiceReturnStatus.FullyUsed;

                await _unitOfWork.BeginTransactionAsync();

                await _unitOfWork.TableRepository<TbPurchaseReturn>().UpdateAsync(purchaseReturn);

                // get  Original Invoice to update remaining to pay
                var invoice = await _unitOfWork.TableRepository<TbPurchaseInvoice>().FindByIdAsync(purchaseReturn.OriginalInvoiceId);

                // Update remaing amount to pay
                var totalPaid = (await _purchaseInvoiceFinancialService.CalculateTotalPaidAmountAsync(invoice.Id)) + dto.CreditAmount;
                invoice.RemainingAmountToPay = invoice.NetTotal - totalPaid;

                //check if no remiaing update status
                if (invoice.RemainingAmountToPay == 0)
                    invoice.PaymentStatus = PaymentStatus.FullyPaid;
                else
                    invoice.PaymentStatus = PaymentStatus.PartiallyPaid;

                await _unitOfWork.TableRepository<TbPurchaseInvoice>().UpdateAsync(invoice);

                // Record usage
                var usage = new TbPurchaseReturnUsage
                {
                    PurchaseReturnId = dto.PurchaseReturnId,
                    UsageType = InvoiceReturnUsageType.ApplyToInvoice,
                    ReferenceId = purchaseReturn.OriginalInvoiceId,
                    UsedAmount = dto.CreditAmount,
                    UsedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbPurchaseReturnUsage>().CreateAsync(usage);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error in ApplyReturnToInvoiceAsync: {Message}", ex.Message);
                throw;
            }

        }

        public async Task<OperationResult> RefundFromSupplierAsync(RefundFromSupplierDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var purchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>().FindByIdAsync(dto.PurchaseReturnId);

                // Update return balance
                var totalUsedBalance = await GetTotalUsedAmountByPurchaseReturnIdAsync(dto.PurchaseReturnId);
                purchaseReturn.AvailableBalance = purchaseReturn.NetTotal - totalUsedBalance;

                // Validation
                if (purchaseReturn.AvailableBalance < dto.TotalAmount)
                    return OperationResult.FailureResult(ErpResources.Return_CashRefundExceedsAvailableBalance);

                var paymentVoucher = new SupplierPaymentDto
                {
                    SupplierId = purchaseReturn.SupplierId,
                    AccountId = dto.AccountId,
                    TotalAmount = dto.TotalAmount,
                    PaymentDate = dto.PaymentDate,
                    Description = dto.Description ?? $"{ErpResources.CashRefundFromPurchaseReturn} {purchaseReturn.ReferenceCode}",
                    Type = PaymentType.Refund,
                    PayOldFirst = false,
                    PurchaseInvoiceIds = new List<Guid>
                {
                    purchaseReturn.OriginalInvoiceId,
                }
                };

                var paymentVoucherResult = await _supplierPaymentVoucherService.CreateAsync(paymentVoucher);

                //update purchase return available balance
                purchaseReturn.AvailableBalance = purchaseReturn.NetTotal - totalUsedBalance - dto.TotalAmount;

                if (purchaseReturn.AvailableBalance < purchaseReturn.NetTotal && purchaseReturn.AvailableBalance > 0)
                    purchaseReturn.ReturnStatus = InvoiceReturnStatus.PartiallyUsed;
                else if (purchaseReturn.AvailableBalance == 0)
                    purchaseReturn.ReturnStatus = InvoiceReturnStatus.FullyUsed;

                await _unitOfWork.TableRepository<TbPurchaseReturn>().UpdateAsync(purchaseReturn);

                // Record usage
                var usage = new TbPurchaseReturnUsage
                {
                    PurchaseReturnId = dto.PurchaseReturnId,
                    UsageType = InvoiceReturnUsageType.RefundCash,
                    ReferenceId = paymentVoucherResult.Id,  
                    UsedAmount = dto.TotalAmount,
                    UsedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbPurchaseReturnUsage>().CreateAsync(usage);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error in RefundFromSupplierAsync: {Message}", ex.Message);
                throw;
            }

        }

        public async Task<IEnumerable<PurchaseReturnUsageDto>> GetUsagesByInvoiceAsync(Guid invoiceId)
        {
            try
            {
                var usages = await _unitOfWork.TableRepository<TbPurchaseReturnUsage>().GetAsync(u => u.ReferenceId == invoiceId && u.UsageType == InvoiceReturnUsageType.ApplyToInvoice);
                var usageDtos = _mapper.MapList<TbPurchaseReturnUsage, PurchaseReturnUsageDto>(usages);

                // Get Organization TimeZone 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in usageDtos)
                    dto.UsedDate = TimeZoneInfo.ConvertTimeFromUtc(dto.UsedDate, orgTimeZone);

                return usageDtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetUsagesByInvoiceAsync: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<PurchaseReturnUsageDto>> GetUsagesByPurchaseReturnIdAsync(Guid purchaseReturnId)
        {
            try
            {
                var usages = await _unitOfWork.TableRepository<TbPurchaseReturnUsage>().GetAsync(u => u.PurchaseReturnId == purchaseReturnId);
                var usageDtos = _mapper.MapList<TbPurchaseReturnUsage, PurchaseReturnUsageDto>(usages);

                // Get Organization TimeZone 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in usageDtos)
                    dto.UsedDate = TimeZoneInfo.ConvertTimeFromUtc(dto.UsedDate, orgTimeZone);

                return usageDtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetUsagesByPurchaseReturnIdAsync: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<decimal> GetTotalUsedAmountByPurchaseReturnIdAsync(Guid purchaseReturnId)
        {
            try
            {
                var totalUsedAmount = (await _unitOfWork.TableRepository<TbPurchaseReturnUsage>().GetAsync(a => a.PurchaseReturnId == purchaseReturnId)).Sum(u => u.UsedAmount);
                return totalUsedAmount;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetTotalUsedAmountByPurchaseReturnIdAsync: {Message}", ex.Message);
                throw;
            }
        }
    }
}
