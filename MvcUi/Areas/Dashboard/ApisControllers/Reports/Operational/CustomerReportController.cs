using BL.Contracts.Services.Reports.Operational.Customer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Reports.Operational.Customer;
using Shared.DTOs.Unit;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Operational
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerReportController : DashboardController
    {
        private readonly ICustomerReportService  _CustomerReportService;
        public CustomerReportController(
            ICustomerReportService customerReportService,
            Serilog.ILogger logger) : base(logger)
        {
            _CustomerReportService = customerReportService;
        }


        [HttpGet("get-kpis")]
        public async Task<IActionResult> GetKPIsAsync()
        {
            try
            {
                var kpis = await _CustomerReportService.GetKPIsAsync();
                if (kpis == null)
                {
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });
                }

                return Ok(new ResponseModel<SpCustomerBalanceReportKpiDto>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = kpis
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }



        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] BaseSearchCriteriaModel criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _CustomerReportService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<SpCustomerBalanceReportDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<SpCustomerBalanceReportDto>>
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
    }
}
