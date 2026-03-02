using BL.Contracts.Services.Reports.Financial.BalanceSheet;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Reports.Financial.BalanceSheet;
using Shared.DTOs.Reports.Financial.SearchDtos;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Financial
{
    [Route("api/[controller]")]
    [ApiController]
    public class BalanceSheetController : DashboardController
    {
        private readonly IBalanceSheetService _balanceSheetService;

        public BalanceSheetController(
            Serilog.ILogger logger,
            IBalanceSheetService balanceSheetService) : base(logger)
        {
            _balanceSheetService = balanceSheetService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] BalanceSheetSearchDto criteria)
        {
            try
            {

                var result = await _balanceSheetService.GetBalanceSheetAsync(criteria);

                if (result == null || !result.Any())
                {
                    return Ok(new ResponseModel<IEnumerable<SpBalanceSheetDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<IEnumerable<SpBalanceSheetDto>>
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
