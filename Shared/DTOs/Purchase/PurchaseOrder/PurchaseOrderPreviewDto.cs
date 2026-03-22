using Shared.DTOs.Attachment;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderPreviewDto
    {
        public VwPurchaseOrderDetailDto PurchaseOrder { get; set; } = new();
        public List<PurchaseOrderItemDto> Items { get; set; } = new List<PurchaseOrderItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
