using Shared.DTOs.Attachment;
using Shared.DTOs.Organization;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderPreviewDto
    {
        public VwPurchaseOrderDetailDto PurchaseOrder { get; set; } = new();
        public List<PurchaseOrderItemDto> Items { get; set; } = new List<PurchaseOrderItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
