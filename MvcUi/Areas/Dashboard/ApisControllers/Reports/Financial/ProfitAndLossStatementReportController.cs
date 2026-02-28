using BL.Contracts.Services.Reports.Financial.ProfitAndLoss;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Reports.Financial.ProfitAndLoss;
using Shared.DTOs.Reports.Financial.SearchDtos;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Financial
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfitAndLossStatementReportController : DashboardController
    {
        private readonly IProfitAndLossStatementReportService _profitAndLossService;

        public ProfitAndLossStatementReportController(
            IProfitAndLossStatementReportService profitAndLossService,
            Serilog.ILogger logger) : base(logger)
        {
            _profitAndLossService = profitAndLossService;
        }

        [HttpGet("statement")]
        public async Task<IActionResult> GetStatement([FromQuery] ProfitAndLossSearchDto searchDto)
        {
            try
            {
                if (searchDto == null) searchDto = new ProfitAndLossSearchDto();

                if (searchDto.IgnoreDateFilter)
                {
                    searchDto.StartDate = null;
                    searchDto.EndDate = null;
                }

                var statement = await _profitAndLossService.GetStatementAsync(searchDto);
                if (statement == null)
                {
                    return Ok(new ResponseModel<string>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = null
                    });
                }

                return Ok(new ResponseModel<SpProfitAndLossStatementDto>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.DataRetrieved,
                    Data = statement
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
