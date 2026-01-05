using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class PurchaseReturnPreviewDto
    {
        public VwPurchaseReturnDetailDto PurchaseReturn { get; set; } = new();
        public List<PurchaseReturnItemDto> Items { get; set; } = new List<PurchaseReturnItemDto>();
        public List<PurchaseReturnUsageDto> Usages { get; set; } = new List<PurchaseReturnUsageDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
