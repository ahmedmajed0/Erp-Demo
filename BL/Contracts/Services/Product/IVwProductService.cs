using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Product
{
    public interface IVwProductService
    {
        Task<PaginatedDataModel<VwProductDto>> GetPageAsync(ProductSearchDto searchModel);

        Task<PaginatedDataWithExtras<VwProductDto, ProductTabCounts>> GetPageWithExtrasAsync(
            ProductSearchDto searchModel);

        Task<IEnumerable<VwProductDto>> GetAllAsync();
        Task<VwProductDto> FindByIdAsync(Guid productId);
    }
}
