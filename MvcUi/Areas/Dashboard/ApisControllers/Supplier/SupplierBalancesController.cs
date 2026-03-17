using BL.Contracts.Services.Supplier;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Category;
using Shared.DTOs.Supplier.Balance;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Supplier
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierBalancesController : DashboardController
    {
        private readonly ISupplierBalanceService _supplierBalanceService;
        public SupplierBalancesController(
            Serilog.ILogger logger,
            ISupplierBalanceService supplierBalanceService)
            : base(logger)
        {
            _supplierBalanceService = supplierBalanceService;
        }

        /// <summary>
        /// Adjust supplier balance.
        /// </summary>
        [HttpPost("adjust-balance")]
        [Authorize]
        public async Task<IActionResult> SaveAsync([FromBody] AdjustSupplierBalanceDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _supplierBalanceService.AdjustSupplierBalanceAsync(dto);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.SaveFailed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
