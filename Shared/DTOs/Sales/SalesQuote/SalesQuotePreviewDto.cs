using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesQuote
{
    public class SalesQuotePreviewDto
    {
        public VwSalesQuoteDetailDto SalesQuote { get; set; } = new();
        public List<SalesQuoteItemDto> Items { get; set; } = new List<SalesQuoteItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
