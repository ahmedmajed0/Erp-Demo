using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;

namespace Ui.Areas.Dashboard.ViewModels.Purchase.PurchaseReturn
{
    public class PurchaseReturnFormViewModel
    {
        public PurchaseInvoicePreviewDto OriginalInvoiceDetails { get; set; } = new();
        public PurchaseReturnDto PurchaseReturn { get; set; } = new();
    }
}
