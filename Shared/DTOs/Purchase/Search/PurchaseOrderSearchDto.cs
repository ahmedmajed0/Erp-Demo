using Common.Enumerations;
using Shared.GeneralModels.SearchCriteriaModels;

namespace Shared.DTOs.Purchase.Search
{
    public class PurchaseOrderSearchDto : BaseSearchCriteriaModel
    {
        public Guid? SupplierId { get; set; }
        public Guid? WarehouseId { get; set; }
        public ExtendedDocumentStatus? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ReferenceCode { get; set; }
    }
}
