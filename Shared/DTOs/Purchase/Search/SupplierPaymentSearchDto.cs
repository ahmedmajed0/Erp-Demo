using Shared.GeneralModels.SearchCriteriaModels;

namespace Shared.DTOs.Purchase.Search
{
    public class SupplierPaymentSearchDto : BaseSearchCriteriaModel
    {
        public string? ReferenceCode { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public Guid? SupplierId { get; set; }
        public Guid? AccountId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
