using BL.Contracts.Services.Purchase.PurchaseInvoice;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseReturn;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Views.SupplierPaymentVoucher;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceFinancialService : IPurchaseInvoiceFinancialService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public PurchaseInvoiceFinancialService(
            IUnitOfWork unitOfWork,
            ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        /// <summary>
        /// حساب إجمالي المبلغ المدفوع على الفاتورة (سندات + مرتجعات)
        /// </summary>
        public async Task<decimal> CalculateTotalPaidAmountAsync(Guid invoiceId)
        {
            var paidWithVouchers = await CalculatePaidWithVouchersAsync(invoiceId);
            var paidWithReturns = await CalculatePaidWithReturnsAsync(invoiceId);

            return paidWithVouchers + paidWithReturns;
        }

        /// <summary>
        /// حساب المدفوع عن طريق السندات (Payment فقط، بدون Receipt)
        /// </summary>
        public async Task<decimal> CalculatePaidWithVouchersAsync(Guid invoiceId)
        {
            // ✅ Option 1: Using View
            var totalPaid = (await _unitOfWork.Repository<VwSupplierPaymentDetail>()
                .GetAsync(x => x.PurchaseInvoiceId == invoiceId
                            && x.Type == PaymentType.Payment
                            && x.IsDeleted == false))
                .Sum(x => (decimal?)x.PaidAmount) ?? 0;

            return totalPaid;

        }

        /// <summary>
        /// حساب المدفوع عن طريق المرتجعات المطبقة على الفاتورة
        /// </summary>
        public async Task<decimal> CalculatePaidWithReturnsAsync(Guid invoiceId)
        {
            var totalPaid = (await _unitOfWork.TableRepository<TbPurchaseReturnUsage>()
                .GetAsync(x => x.ReferenceId == invoiceId
                            && x.UsageType == PurchaseReturnUsageType.ApplyToInvoice
                            && x.IsDeleted == false))
                .Sum(x => (decimal?)x.UsedAmount) ?? 0;

            return totalPaid;
        }

        /// <summary>
        /// حساب المبلغ المسترد من المورد (Receipts)
        /// </summary>
        public async Task<decimal> CalculateTotalReceivedAmountAsync(Guid invoiceId)
        {
            // ✅ Option 1: Using View
            var totalReceived = (await _unitOfWork.Repository<VwSupplierPaymentDetail>()
                .GetAsync(x => x.PurchaseInvoiceId == invoiceId
                            && x.Type == PaymentType.Receipt
                            && x.IsDeleted == false))
                .Sum(x => (decimal?)x.PaidAmount) ?? 0;

            return totalReceived;

        }

    }
}
