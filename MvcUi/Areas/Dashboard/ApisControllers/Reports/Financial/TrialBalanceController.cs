using BL.Contracts.Services.Reports.Financial.BalanceSheet;
using BL.Contracts.Services.Reports.Financial.TrialBalance;
using BL.Services.Reports.Financial.BalanceSheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Reports.Financial.BalanceSheet;
using Shared.DTOs.Reports.Financial.SearchDtos;
using Shared.DTOs.Reports.Financial.TrialBalance;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Financial
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrialBalanceController : DashboardController
    {
        private readonly ITrialBalanceService _trialBalanceService;

        public TrialBalanceController(
            Serilog.ILogger logger,
            ITrialBalanceService trialBalanceService) : base(logger)
        {
            _trialBalanceService = trialBalanceService;
        }


        [HttpGet("get-trial-balance")]
        public async Task<IActionResult> GetTrialBalanceAsync([FromQuery] TrialBalanceSearchDto criteria)
        {
            try
            {

                var result = await _trialBalanceService.GetTrialBalanceAsync(criteria);

                if (result == null || !result.Any())
                {
                    return Ok(new ResponseModel<IEnumerable<SpTrialBalanceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<IEnumerable<SpTrialBalanceDto>>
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
