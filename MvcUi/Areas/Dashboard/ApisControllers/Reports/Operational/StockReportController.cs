using BL.Contracts.Services.Product;
using BL.Contracts.Services.Reports.Operational.Stock;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Reports.Operational.Stock;
using Shared.DTOs.Tax;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using System.Linq;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Operational
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockReportController : DashboardController
    {
        private readonly IStockReportService _stockReportService;

        public StockReportController(
            IStockReportService stockReportService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _stockReportService = stockReportService;
        }

        /// <summary>
        /// Searches products for reporting with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] ProductSearchDto criteria)
        {
            try
            {
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _stockReportService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<SpStockReportDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<SpStockReportDto>>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.DataRetrieved,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Retrieves report kpis for cards.
        /// </summary>
        [HttpGet("get-report-kpis")]
        [Authorize]
        public async Task<IActionResult> GetAsync()
        {
            try
            {

                var reportKpis = await _stockReportService.GetKPIs();
                if (reportKpis == null)
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<VwStockReportKPIDto>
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
    }
}
