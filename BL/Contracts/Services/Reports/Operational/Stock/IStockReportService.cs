using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Reports.Operational.Stock;
using Shared.GeneralModels.PaginationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Operational.Stock
{
    public interface IStockReportService
    {
        Task<PaginatedDataModel<SpStockReportDto>> GetPageAsync(ProductSearchDto searchModel);
        Task<VwStockReportKPIDto> GetKPIs();
    }
}
