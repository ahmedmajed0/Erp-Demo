using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Services.Base;
using Common.Enumerations.CustomerPaymentVoucher;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseReturn;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Resources;
using Serilog;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Sales.SalesReturn;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Sales.SalesReturn
{
    public class SalesReturnUsageService : BaseService<TbSalesReturnUsage, SalesReturnUsageDto>, ISalesReturnUsageService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITimeZoneService _timeZoneService;
        private readonly IRequestContextService _requestContext;
        private readonly ISalesInvoiceFinancialService _salesInvoiceFinancialService;
        private readonly ICustomerPaymentVoucherService _customerPaymentVoucherService;



        public SalesReturnUsageService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext,
            ISalesInvoiceFinancialService salesInvoiceFinancialService,
            ICustomerPaymentVoucherService customerPaymentVoucherService)
            : base(unitOfWork.TableRepository<TbSalesReturnUsage>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _timeZoneService = timeZoneService;
            _salesInvoiceFinancialService = salesInvoiceFinancialService;
            _customerPaymentVoucherService = customerPaymentVoucherService;
        }

        public async Task<OperationResult> ApplySalesReturnAsCreditAsync(ApplySalesReturnAsCreditDto dto)
        {
            try
            {

                var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindByIdAsync(dto.SalesReturnId);

                // Validation
                if (salesReturn.AvailableBalance < dto.CreditAmount)
                    return OperationResult.FailureResult(ErpResources.InsufficientBalance);



                //update available balance
                var totalUsedBalance = (await GetTotalUsedAmountBySalesReturnIdAsync(dto.SalesReturnId)) + dto.CreditAmount;
                salesReturn.AvailableBalance = salesReturn.NetTotal - totalUsedBalance;

                if (salesReturn.AvailableBalance < salesReturn.NetTotal && salesReturn.AvailableBalance > 0)
                    salesReturn.ReturnStatus = InvoiceReturnStatus.PartiallyUsed;
                else if (salesReturn.AvailableBalance == 0)
                    salesReturn.ReturnStatus = InvoiceReturnStatus.FullyUsed;

                await _unitOfWork.BeginTransactionAsync();

                await _unitOfWork.TableRepository<TbSalesReturn>().UpdateAsync(salesReturn);

                // get  Original Invoice to update remaining to pay
                var invoice = await _unitOfWork.TableRepository<TbSalesInvoice>().FindByIdAsync(salesReturn.OriginalInvoiceId);

                // Update remaing amount to pay
                var totalPaid = (await _salesInvoiceFinancialService.CalculateTotalPaidAmountAsync(invoice.Id)) + dto.CreditAmount;
                invoice.RemainingAmountToPay = invoice.NetTotal - totalPaid;

                //check if no remiaing update status
                if (invoice.RemainingAmountToPay == 0)
                    invoice.PaymentStatus = PaymentStatus.FullyPaid;
                else
                    invoice.PaymentStatus = PaymentStatus.PartiallyPaid;

                await _unitOfWork.TableRepository<TbSalesInvoice>().UpdateAsync(invoice);

                // Record usage
                var usage = new TbSalesReturnUsage
                {
                    SalesReturnId = dto.SalesReturnId,
                    UsageType = InvoiceReturnUsageType.ApplyToInvoice,
                    ReferenceId = salesReturn.OriginalInvoiceId,
                    UsedAmount = dto.CreditAmount,
                    UsedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbSalesReturnUsage>().CreateAsync(usage);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error in UseReturnToPayInvoiceAsync: {Message}", ex.Message);
                throw;
            }

        }

        public async Task<OperationResult> RefundToCustomerAsync(RefundToCustomerDto dto)
        {
            try
            {
                var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindByIdAsync(dto.SalesReturnId);

                // Update return balance
                var totalUsedBalance = await GetTotalUsedAmountBySalesReturnIdAsync(dto.SalesReturnId);
                salesReturn.AvailableBalance = salesReturn.NetTotal - totalUsedBalance;

                // Validation
                if (salesReturn.AvailableBalance < dto.TotalAmount)
                    return OperationResult.FailureResult(ErpResources.Return_CashRefundExceedsAvailableBalance);

                var customerPayment = new CustomerPaymentVoucherDto
                {
                    CustomerId = salesReturn.CustomerId,
                    AccountId = dto.AccountId,
                    TotalAmount = dto.TotalAmount,
                    PaymentDate = dto.PaymentDate,
                    Description = dto.Description ?? $"{ErpResources.CashRefundFromSalesReturn} {salesReturn.ReferenceCode}",
                    Type = CustomerVoucherType.Refund,
                    PayOldFirst = false,
                    SalesInvoiceIds = new List<Guid>
                    {
                        salesReturn.OriginalInvoiceId,
                    }
                };

                await _unitOfWork.BeginTransactionAsync();

                var customerPaymentResult = await _customerPaymentVoucherService.CreateAsync(customerPayment);

                //update purchase return available balance
                salesReturn.AvailableBalance = salesReturn.NetTotal - totalUsedBalance - dto.TotalAmount;
                await _unitOfWork.TableRepository<TbSalesReturn>().UpdateAsync(salesReturn);

                // Record usage
                var usage = new TbSalesReturnUsage
                {
                    SalesReturnId = dto.SalesReturnId,
                    UsageType = InvoiceReturnUsageType.RefundCash,
                    ReferenceId = customerPaymentResult.Id,  // Link with customer payment
                    UsedAmount = dto.TotalAmount,
                    UsedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbSalesReturnUsage>().CreateAsync(usage);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error($"Error in RefundToCustomerAsync: Message:{ex.Message}");
                throw;
            }

        }

        public async Task<IEnumerable<SalesReturnUsageDto>> GetUsagesByInvoiceAsync(Guid invoiceId)
        {
            try
            {
                var usages = await _unitOfWork.TableRepository<TbSalesReturnUsage>().GetAsync(u => u.ReferenceId == invoiceId && u.UsageType == InvoiceReturnUsageType.ApplyToInvoice);
                var usageDtos = _mapper.MapList<TbSalesReturnUsage, SalesReturnUsageDto>(usages);

                // Get Organization TimeZone 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in usageDtos)
                    dto.UsedDate = TimeZoneInfo.ConvertTimeFromUtc(dto.UsedDate, orgTimeZone);

                return usageDtos;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in GetUsagesByInvoiceAsync: Message:{ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<SalesReturnUsageDto>> GetUsagesBySalesReturnIdAsync(Guid salesReturnId)
        {
            try
            {
                var usages = await _unitOfWork.TableRepository<TbSalesReturnUsage>().GetAsync(u => u.SalesReturnId == salesReturnId);
                var usageDtos = _mapper.MapList<TbSalesReturnUsage, SalesReturnUsageDto>(usages);

                // Get Organization TimeZone 
                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                //  Transform UTC → Local 
                foreach (var dto in usageDtos)
                    dto.UsedDate = TimeZoneInfo.ConvertTimeFromUtc(dto.UsedDate, orgTimeZone);

                return usageDtos;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in GetUsagesBySalesReturnIdAsync: Message: {ex.Message}");
                throw;
            }
        }

        public async Task<decimal> GetTotalUsedAmountBySalesReturnIdAsync(Guid salesReturnId)
        {
            try
            {
                var totalUsedAmount = (await _unitOfWork.TableRepository<TbSalesReturnUsage>().GetAsync(a => a.SalesReturnId == salesReturnId)).Sum(u => u.UsedAmount);
                return totalUsedAmount;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error in GetTotalUsedAmountBySalesReturnIdAsync: Message: {ex.Message}");
                throw;
            }
        }
    }
}
