using BL.Contracts.Services.Sales.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.Customer.Balance;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Sales.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerBalancesController : DashboardController
    {
        private readonly ICustomerBalanceService _customerBalanceService;
        public CustomerBalancesController(
            Serilog.ILogger logger,
            ICustomerBalanceService customerBalanceService)
            : base(logger)
        {
            _customerBalanceService = customerBalanceService;
        }

        /// <summary>
        /// Adjust customer balance.
        /// </summary>
        [HttpPost("adjust-balance")]
        [Authorize]
        public async Task<IActionResult> SaveAsync([FromBody] AdjustCustomerBalanceDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _customerBalanceService.AdjustCustomerBalanceAsync(dto);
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
