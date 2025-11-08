using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Product;
using Domains.Entities.Tax;
using Shared.DTOs.Product;
using Shared.DTOs.Tax;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Tax
{
    public interface ITaxService : IBaseService<TbTax, TaxDto>
    {
        Task<bool> SaveAsync(TaxDto dto, Guid organizationId, Guid userId);
        Task<PaginatedDataModel<TaxDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId);
        Task<IEnumerable<TaxDto>> GetAllAsync(Guid OrganizationId);
    }
}
