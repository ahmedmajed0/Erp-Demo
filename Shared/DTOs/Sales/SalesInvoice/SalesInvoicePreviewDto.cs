using Shared.DTOs.Attachment;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesInvoice
{
    public class SalesInvoicePreviewDto
    {
        public VwSalesInvoiceDetailDto Invoice { get; set; } = new();
        public List<SalesInvoiceItemDto> Items { get; set; } = new List<SalesInvoiceItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();

        //For Payments
        public CustomerPaymentVoucherDto CustomerPaymentVoucher { get; set; } = new();
        public IEnumerable<VwCustomerPaymentDetailDto> CustomerPayments { get; set; } = new List<VwCustomerPaymentDetailDto>();
        public IEnumerable<SalesReturnUsageDto> SalesReturnUsages { get; set; } = new List<SalesReturnUsageDto>();
    }
}
