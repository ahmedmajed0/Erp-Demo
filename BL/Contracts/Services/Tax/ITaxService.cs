using BL.Contracts.Services.Base;
using Domains.Entities.Tax;
using Shared.DTOs.Tax;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.Tax
{
    public interface ITaxService : IBaseService<TbTax, TaxDto>
    {
        Task<PaginatedDataModel<TaxDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
    }
}
