using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.SupplierPayments;

namespace Ui.Areas.Dashboard.ViewModels.Purchase.PurchaseInvoice
{
    public class PurchaseInvoicePageViewModel
    {
        public PurchaseInvoicePreviewDto Preview { get; set; } = new();
        public SupplierPaymentDto SupplierPayment { get; set; } = new();
    }
}
