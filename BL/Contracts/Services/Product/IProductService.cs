using BL.Contracts.Services.Base;
using Domains.Entities.Product;
using Shared.DTOs.Product;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Product
{
    public interface IProductService : IBaseService<TbProduct, ProductDto>
    {
        Task<OperationResult> CreateAsync(ProductFormDto dto);
        Task<OperationResult> UpdateAsync(ProductFormDto dto);


        // View — Dropdown In Invoices
        Task<IEnumerable<VwProductDto>> GetProductsForSelectionAsync();
    }
}
