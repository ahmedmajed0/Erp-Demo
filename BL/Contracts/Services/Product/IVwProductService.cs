using DAL.Models;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Product
{
    public interface IVwProductService
    {
        Task<PaginatedDataModel<VwProductDto>> GetPageAsync(ProductSearchDto searchModel, Guid organizationId);

        Task<PaginatedDataWithExtras<VwProductDto, ProductTabCounts>> GetPageWithExtrasAsync(
            ProductSearchDto searchModel,
            Guid organizationId);

        Task<IEnumerable<VwProductDto>> GetAllAsync(Guid organizationId);
        Task<VwProductDto> FindByIdAsync(Guid productId);
    }
}
