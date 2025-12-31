using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Category;
using Domains.Entities.PaymentTerm;
using Shared.DTOs.Category;
using Shared.DTOs.PaymentTerm;
using Shared.DTOs.Tax;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.PaymentTerm
{
    public interface IPaymentTermService : IBaseService<TbPaymentTerm, PaymentTermDto>
    {
        Task<PaginatedDataModel<PaymentTermDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
    }
}
