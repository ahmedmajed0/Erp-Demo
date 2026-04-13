using Shared.GeneralModels.SearchCriteriaModels;

namespace Shared.DTOs.Sales.Search
{
    public class SalesSearchDto : BaseSearchCriteriaModel
    {
        public Guid? CustomerId { get; set; }
        public Guid? WarehouseId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ReferenceCode { get; set; }
    }
}
