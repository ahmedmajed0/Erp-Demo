using Shared.DTOs.Reports.Operational.Sales;
using Shared.DTOs.Reports.Operational.SearchDtos;
using Shared.DTOs.Reports.Operational.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Operational.Sales
{
    public interface ISalesReportService
    {
        // 1️⃣ KPIs
        Task<SpSalesDashboardKpiDto> GetKPIsAsync(SalesReportSearchDto searchDto);

        // 2️⃣ Trend Chart
        Task<IEnumerable<SpSalesTrendChartDto>> GetSalesTrendAsync(SalesReportSearchDto searchDto);

        // 3️⃣ Top Customers
        Task<IEnumerable<SpTopBuyingCustomerDto>> GetTopBuyingCustomersAsync(SalesReportSearchDto searchDto);

        // 4️⃣ Top Products
        Task<IEnumerable<SpTopSellingProductDto>> GetTopSellingProductsAsync(SalesReportSearchDto searchDto);
    }
}
