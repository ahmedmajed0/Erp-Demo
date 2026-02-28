using BL.Contracts.Services.Reports.Operational.Sales;
using BL.Contracts.Services.Reports.Operational.Stock;
using BL.Services.Reports.Operational.Stock;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Reports.Operational.Sales;
using Shared.DTOs.Reports.Operational.SearchDtos;
using Shared.DTOs.Reports.Operational.Stock;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Operational
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReportController : DashboardController
    {
        private readonly ISalesReportService _salesReportService;

        public SalesReportController(
            Serilog.ILogger logger,
            ISalesReportService salesReportService)
            : base(logger)
        {
            _salesReportService = salesReportService;
        }


        /// <summary>
        /// Retrieves report kpis for cards.
        /// </summary>
        [HttpGet("get-kpis")]
        [Authorize]
        public async Task<IActionResult> GetKPIsAsync([FromQuery] SalesReportSearchDto searchDto)
        {
            try
            {

                var reportKpis = await _salesReportService.GetKPIsAsync(searchDto);
                if (reportKpis == null)
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<SpSalesDashboardKpiDto>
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
        /// Retrieves report sales Trend Chart.
        /// </summary>
        [HttpGet("get-trendChart")]
        [Authorize]
        public async Task<IActionResult> GetSalesTrendChartAsync([FromQuery] SalesReportSearchDto searchDto)
        {
            try
            {

                var salesTrends = await _salesReportService.GetSalesTrendAsync(searchDto);
                if (salesTrends == null || !salesTrends.Any()) 
                    return NotFound(new ResponseModel<string>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<SpSalesTrendChartDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = salesTrends
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Retrieves report Top Buying Customers.
        /// </summary>
        [HttpGet("get-topCustomers")]
        [Authorize]
        public async Task<IActionResult> GetTopBuyingCustomersAsync([FromQuery] SalesReportSearchDto searchDto)
        {
            try
            {

                var topBuyingCustomers = await _salesReportService.GetTopBuyingCustomersAsync(searchDto);
                if (topBuyingCustomers == null || !topBuyingCustomers.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<SpTopBuyingCustomerDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = topBuyingCustomers
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Retrieves report Top Selling Products.
        /// </summary>
        [HttpGet("get-topProducts")]
        [Authorize]
        public async Task<IActionResult> GetTopSellingProductsAsync([FromQuery] SalesReportSearchDto searchDto)
        {
            try
            {

                var topSellingProducts = await _salesReportService.GetTopSellingProductsAsync(searchDto);
                if (topSellingProducts == null || !topSellingProducts.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<SpTopSellingProductDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = topSellingProducts
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
