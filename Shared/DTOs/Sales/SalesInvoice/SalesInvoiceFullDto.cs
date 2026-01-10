using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesInvoice
{
    public class SalesInvoiceFullDto
    {
        public VwSalesInvoiceDetailDto Invoice { get; set; } = new();
        public List<SalesInvoiceItemDto> Items { get; set; } = new List<SalesInvoiceItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
