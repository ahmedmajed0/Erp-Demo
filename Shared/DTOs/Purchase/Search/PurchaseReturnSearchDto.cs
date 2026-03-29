using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseReturn;
using Shared.GeneralModels.SearchCriteriaModels;

namespace Shared.DTOs.Purchase.Search
{
    public class PurchaseReturnSearchDto : BaseSearchCriteriaModel
    {
        public Guid? SupplierId { get; set; }
        public Guid? WarehouseId { get; set; }
        public DocumentStatus? Status { get; set; }
        public InvoiceReturnStatus? ReturnStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ReferenceCode { get; set; }
    }
}
