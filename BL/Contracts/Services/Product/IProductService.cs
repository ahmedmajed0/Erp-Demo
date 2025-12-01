using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Shared.DTOs.Organization;
using Shared.DTOs.Product;
using Shared.DTOs.Warehouse;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Product
{
    public interface IProductService : IBaseService<TbProduct, ProductDto>
    {
        Task<bool> SaveAsync(ProductDto dto, Guid organizationId, Guid userId);
        Task<OperationResult> CreateAsync(ProductFormDto dto, Guid organizationId, Guid userId);
        Task<OperationResult> UpdateAsync(ProductFormDto dto, Guid organizationId, Guid userId);
        Task<IEnumerable<ProductDto>> GetAllAsync(Guid organizationId);


    }
}
