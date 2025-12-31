using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceFinancialService
    {
        /// <summary>
        /// حساب إجمالي المبلغ المدفوع على الفاتورة
        /// </summary>
        Task<decimal> CalculateTotalPaidAmountAsync(Guid invoiceId);

        /// <summary>
        /// حساب إجمالي المبلغ المدفوع عن طريق السندات فقط
        /// </summary>
        Task<decimal> CalculatePaidWithVouchersAsync(Guid invoiceId);

        /// <summary>
        /// حساب إجمالي المبلغ المدفوع عن طريق المرتجعات فقط
        /// </summary>
        Task<decimal> CalculatePaidWithReturnsAsync(Guid invoiceId);


        /// <summary>
        /// حساب إجمالي المبلغ المسترد (Receipts من المورد)
        /// </summary>
        Task<decimal> CalculateTotalReceivedAmountAsync(Guid invoiceId);
    }
}
