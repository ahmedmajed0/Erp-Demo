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
        Task<OperationResult> CreateAsync(ProductFormDto dto);
        Task<OperationResult> UpdateAsync(ProductFormDto dto);
    }
}
