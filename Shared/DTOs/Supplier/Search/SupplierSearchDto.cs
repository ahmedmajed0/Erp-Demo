using Shared.GeneralModels.SearchCriteriaModels;

namespace Shared.DTOs.Supplier.Search
{
    public class SupplierSearchDto : BaseSearchCriteriaModel
    {
        public string? Name { get; set; } = "";
        public string? ReferenceCode { get; set; } = "";
    }
}
