using Shared.DTOs.Reports.Operational.Purchase;
using Shared.DTOs.Reports.Operational.Sales;
using Shared.DTOs.Reports.Operational.SearchDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Operational.Purchase
{
    public interface IPurchaseReportService
    {
        // 1️⃣ KPIs
        Task<SpPurchaseDashboardKpiDto> GetKPIsAsync(PurchaseReportSearchDto searchDto);

        // 2️⃣ Trend Chart
        Task<IEnumerable<SpPurchaseTrendChartDto>> GetPurcahseTrendAsync(PurchaseReportSearchDto searchDto);

        // 3 Top Returned Products
        Task<IEnumerable<SpTopReturnedProductsBySupplierDto>> GetTopReturnedProductsBySupplierAsync(PurchaseReportSearchDto searchDto);
    }
}
