using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class SalesReturnPreviewDto
    {
        public VwSalesReturnDetailDto SalesReturn { get; set; } = new();
        public List<SalesReturnItemDto> Items { get; set; } = new List<SalesReturnItemDto>();
        public List<SalesReturnUsageDto> Usages { get; set; } = new List<SalesReturnUsageDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
