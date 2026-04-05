using Shared.GeneralModels.SearchCriteriaModels;

namespace Shared.DTOs.Purchase.Search
{
    public class SupplierSearchDto : BaseSearchCriteriaModel
    {
        public string? Name { get; set; } = "";
        public string? ReferenceCode { get; set; } = "";
    }
}
