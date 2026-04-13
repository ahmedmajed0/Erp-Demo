using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;

namespace Ui.Areas.Dashboard.ViewModels.Sales.SalesReturn
{
    public class SalesReturnFormViewModel
    {
        public SalesInvoicePreviewDto OriginalInvoiceDetails { get; set; } = new();
        public SalesReturnDto SalesReturn { get; set; } = new();
    }
}
