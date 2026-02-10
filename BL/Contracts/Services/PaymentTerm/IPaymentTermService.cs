using BL.Contracts.Services.Base;
using Domains.Entities.PaymentTerm;
using Shared.DTOs.PaymentTerm;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.PaymentTerm
{
    public interface IPaymentTermService : IBaseService<TbPaymentTerm, PaymentTermDto>
    {
        Task<PaginatedDataModel<PaymentTermDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
    }
}
