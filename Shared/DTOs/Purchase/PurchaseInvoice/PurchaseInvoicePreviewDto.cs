using Shared.DTOs.Attachment;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.SupplierPayments;

namespace Shared.DTOs.Purchase.PurchaseInvoice
{
    public class PurchaseInvoicePreviewDto
    {
        public VwPurchaseInvoiceDetailDto Invoice { get; set; } = new();
        public List<PurchaseInvoiceItemDto> Items { get; set; } = new List<PurchaseInvoiceItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
        public IEnumerable<VwSupplierPaymentDetailDto> SupplierPayments { get; set;} = new List<VwSupplierPaymentDetailDto>();
        public IEnumerable<PurchaseReturnUsageDto> PurchaseReturnUsages { get; set;} = new List<PurchaseReturnUsageDto>();
    }
}
