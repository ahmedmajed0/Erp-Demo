using Shared.DTOs.Base;

namespace Shared.DTOs.Purchase.SupplierPayments
{
    public class SupplierPaymentItemDto : BaseDto
    {
        public Guid VoucherId { get; set; }
        public Guid PurchaseInvoiceId { get; set; }
        public decimal PaidAmount { get; set; }
    }
}
