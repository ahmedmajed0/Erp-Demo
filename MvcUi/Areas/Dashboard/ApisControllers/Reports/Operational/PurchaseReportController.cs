using BL.Contracts.Services.Reports.Operational.Purchase;
using BL.Contracts.Services.Reports.Operational.Sales;
using BL.Services.Reports.Operational.Sales;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Reports.Operational.Purchase;
using Shared.DTOs.Reports.Operational.Sales;
using Shared.DTOs.Reports.Operational.SearchDtos;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Operational
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseReportController : DashboardController
    {
        private readonly IPurchaseReportService _purchaseReportService;

        public PurchaseReportController(
            Serilog.ILogger logger,
            IPurchaseReportService purchaseReportService)
            : base(logger)
        {
            _purchaseReportService = purchaseReportService;
        }

        /// <summary>
        /// Retrieves report kpis for cards.
        /// </summary>
        [HttpGet("get-kpis")]
        [Authorize]
        public async Task<IActionResult> GetKPIsAsync([FromQuery] PurchaseReportSearchDto searchDto)
        {
            try
            {

                var reportKpis = await _purchaseReportService.GetKPIsAsync(searchDto);
                if (reportKpis == null)
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<SpPurchaseDashboardKpiDto>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = reportKpis
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Retrieves report Trend Chart.
        /// </summary>
        [HttpGet("get-trendChart")]
        [Authorize]
        public async Task<IActionResult> GetPurchaseTrendChartAsync([FromQuery] PurchaseReportSearchDto searchDto)
        {
            try
            {

                var purcahseTrends = await _purchaseReportService.GetPurcahseTrendAsync(searchDto);
                if (purcahseTrends == null || !purcahseTrends.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<SpPurchaseTrendChartDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = purcahseTrends
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Retrieves report Top Returned Products By Supplier.
        /// </summary>
        [HttpGet("get-top-returend-products")]
        [Authorize]
        public async Task<IActionResult> GetTopReturnedProductsAsync([FromQuery] PurchaseReportSearchDto searchDto)
        {
            try
            {

                var topReturnedProducts = await _purchaseReportService.GetTopReturnedProductsBySupplierAsync(searchDto);
                if (topReturnedProducts == null || !topReturnedProducts.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<SpTopReturnedProductsBySupplierDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = topReturnedProducts
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
