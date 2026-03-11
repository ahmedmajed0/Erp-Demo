using BL.Contracts.Services.Accounting.ChartOfAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Accounting.ChartOfAccount
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChartOfAccountsController : DashboardController
    {
        private readonly IChartOfAccountService _chartOfAccountService;
        public ChartOfAccountsController(
            IChartOfAccountService chartOfAccountService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _chartOfAccountService = chartOfAccountService;
        }

        /// <summary>
        /// Retrieves a accounts 
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAsync()
        {
            try
            {


                var accounts = await _chartOfAccountService.GetAllAsync();
                if (accounts == null || !accounts.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<ChartOfAccountDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = accounts
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Retrieves a accounts 
        /// </summary>
        [HttpGet("get-taxes-accounts")]
        [Authorize]
        public async Task<IActionResult> GetTaxesAccountsAsync()
        {
            try
            {


                var accounts = await _chartOfAccountService.GetTaxesAccountsAsync();
                if (accounts == null || !accounts.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<ChartOfAccountDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = accounts
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        // New API endpoint to get next account code
        [HttpGet("next-code")]
        public async Task<IActionResult> GetNextAccountCode([FromQuery] Guid? parentId)
        {
            try
            {
                var nextCode = await _chartOfAccountService.GetNextAccountCodeAsync(parentId);

                // Return JSON with the format your JavaScript expects
                return Json(new
                {
                    success = true,
                    data = new { code = nextCode },
                    message = "Account code generated successfully"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error generating account code: " + ex.Message
                });
            }
        }

        /// <summary>
        /// Exports customers data to an Excel file.
        /// </summary>
        /// <param name="criteria">Search criteria for filtering customers.</param>
        [HttpGet("export")]
        public async Task<IActionResult> ExportToExcel()
        {
            try
            {
                var fileContent = await _chartOfAccountService.ExportAccountsToExcelAsync();

                if (fileContent == null || fileContent.Length == 0)
                {
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });
                }

                var fileName = $"Accounts{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Deletes a Tax by ID.
        /// </summary>
        [HttpPost("archieve")]
        public async Task<IActionResult> Archieve([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var success = await _chartOfAccountService.ArchieveAsync(id);
                if (!success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = ErpResources.ErrorWhileArchivingTheAccount
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = ErpResources.AccountHasBeenArchived
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

    }
}
