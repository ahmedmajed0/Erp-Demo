using BL.Contracts.IMapper;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Services.Base;
using Common.Enumerations.CustomerPaymentVoucher;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseReturn;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Resources;
using Serilog;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Sales.SalesReturn
{
    public class SalesReturnUsageService : BaseService<TbSalesReturnUsage, SalesReturnUsageDto>, ISalesReturnUsageService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISalesInvoiceFinancialService _salesInvoiceFinancialService;
        private readonly ICustomerPaymentVoucherService _customerPaymentVoucherService;



        public SalesReturnUsageService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ISalesInvoiceFinancialService salesInvoiceFinancialService,
            ICustomerPaymentVoucherService customerPaymentVoucherService)
            : base(unitOfWork.TableRepository<TbSalesReturnUsage>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _salesInvoiceFinancialService = salesInvoiceFinancialService;
            _customerPaymentVoucherService = customerPaymentVoucherService;
        }

        public async Task<OperationResult> ApplySalesReturnAsCreditAsync(ApplySalesReturnAsCreditDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindByIdAsync(dto.SalesReturnId);

                // Validation
                if (salesReturn.AvailableBalance < dto.CreditAmount)
                    return OperationResult.FailureResult("المبلغ المطلوب أكبر من الرصيد المتاح");



                //update available balance
                var totalUsedBalance = (await GetTotalUsedAmountBySalesReturnIdAsync(dto.SalesReturnId)) + dto.CreditAmount;
                salesReturn.AvailableBalance = salesReturn.NetTotal - totalUsedBalance;

                if (salesReturn.AvailableBalance < salesReturn.NetTotal && salesReturn.AvailableBalance > 0)
                    salesReturn.Status = InvoiceReturnStatus.PartiallyUsed;
                else if (salesReturn.AvailableBalance == 0)
                    salesReturn.Status = InvoiceReturnStatus.FullyUsed;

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
                    UsedDate = DateTime.Now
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
                await _unitOfWork.BeginTransactionAsync();

                var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>().FindByIdAsync(dto.SalesReturnId);

                // Update return balance
                var totalUsedBalance = await GetTotalUsedAmountBySalesReturnIdAsync(dto.SalesReturnId);
                salesReturn.AvailableBalance = salesReturn.NetTotal - totalUsedBalance;

                // Validation
                if (salesReturn.AvailableBalance < dto.TotalAmount)
                    return OperationResult.FailureResult(ErpResources.PurchaseReturn_CashRefundExceedsAvailableBalance);



                //  إنشاء سند قبض من المورد
                var paymentVoucher = new CustomerPaymentVoucherDto
                {
                    CustomerId = salesReturn.CustomerId,
                    AccountId = dto.AccountId,
                    TotalAmount = dto.TotalAmount,
                    PaymentDate = dto.PaymentDate,
                    Description = dto.Description ?? $"{ErpResources.CashRefundFromPurchaseReturn} {salesReturn.ReferenceCode}",
                    Type = CustomerVoucherType.Refund, 
                    PayOldFirst = false,
                    SalesInvoiceIds = new List<Guid>
                {
                    salesReturn.OriginalInvoiceId,
                }
                };

                var paymentVoucherResult = await _customerPaymentVoucherService.CreateAsync(paymentVoucher);

                //update purchase return available balance
                salesReturn.AvailableBalance = salesReturn.NetTotal - totalUsedBalance - dto.TotalAmount;
                await _unitOfWork.TableRepository<TbSalesReturn>().UpdateAsync(salesReturn);

                // Record usage
                var usage = new TbSalesReturnUsage
                {
                    SalesReturnId = dto.SalesReturnId,
                    UsageType = InvoiceReturnUsageType.RefundCash,
                    ReferenceId = paymentVoucherResult.Id,  //  ربط بسند القبض
                    UsedAmount = dto.TotalAmount,
                    UsedDate = DateTime.Now
                };

                await _unitOfWork.TableRepository<TbSalesReturnUsage>().CreateAsync(usage);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error in RefundToCustomerAsync: {Message}", ex.Message);
                throw;
            }

        }

        public async Task<IEnumerable<SalesReturnUsageDto>> GetUsagesByInvoiceAsync(Guid invoiceId)
        {
            try
            {
                var usages = await _unitOfWork.TableRepository<TbSalesReturnUsage>().GetAsync(u => u.ReferenceId == invoiceId && u.UsageType == InvoiceReturnUsageType.ApplyToInvoice);
                var usageDtos = _mapper.MapList<TbSalesReturnUsage, SalesReturnUsageDto>(usages);
                return usageDtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetUsagesByInvoiceAsync: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<SalesReturnUsageDto>> GetUsagesBySalesReturnIdAsync(Guid salesReturnId)
        {
            try
            {
                var usages = await _unitOfWork.TableRepository<TbSalesReturnUsage>().GetAsync(u => u.SalesReturnId == salesReturnId);
                var usageDtos = _mapper.MapList<TbSalesReturnUsage, SalesReturnUsageDto>(usages);
                return usageDtos;
            }
            catch (Exception ex)
            {
                _logger.Error("Error in GetUsagesBySalesReturnIdAsync: {Message}", ex.Message);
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
                _logger.Error("Error in GetTotalUsedAmountBySalesReturnIdAsync: {Message}", ex.Message);
                throw;
            }
        }
    }
}
