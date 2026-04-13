using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Sales.SalesInvoice;

namespace Ui.Areas.Dashboard.ViewModels.Sales.SalesInvoice
{
    public class SalesInvoicePageViewModel
    {
        public SalesInvoicePreviewDto Preview { get; set; } = new();
        public CustomerPaymentVoucherDto CustomerPayment { get; set; } = new();
    }
}
