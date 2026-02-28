using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.PaginationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Product
{
    public interface ISpGetProductService
    {
        Task<PaginatedDataModel<SpGetProductDto>> GetPageAsync(ProductSearchDto searchModel);
    }
}
