using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Shared.GeneralModels.SearchCriteriaModels;

namespace Shared.DTOs.Purchase.Search
{
    public class PurchaseInvoiceSearchDto : BaseSearchCriteriaModel
    {
        public Guid? SupplierId { get; set; }
        public Guid? WarehouseId { get; set; }
        public DocumentStatus? Status { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ReferenceCode { get; set; }
    }
}
