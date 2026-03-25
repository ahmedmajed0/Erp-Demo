using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.SupplierPaymentVoucher;

namespace Ui.Areas.Dashboard.ViewModels.Purchase.PurchaseInvoice
{
    public class PurchaseInvoicePageViewModel
    {
        public PurchaseInvoicePreviewDto Preview { get; set; } = new();
        public SupplierPaymentVoucherDto SupplierPaymentVoucher { get; set; } = new();
    }
}
