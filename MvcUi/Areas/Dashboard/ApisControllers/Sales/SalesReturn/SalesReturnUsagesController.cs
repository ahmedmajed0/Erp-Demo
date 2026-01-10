using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesReturn;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Sales.SalesReturn
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReturnUsagesController : DashboardController
    {
        private readonly ISalesReturnUsageService _salesReturnUsageService;
        public SalesReturnUsagesController(
            ISalesReturnUsageService salesReturnUsageService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _salesReturnUsageService = salesReturnUsageService;
        }


        [HttpPost("use-return-to-pay")]
        [Authorize]
        public async Task<IActionResult> UseReturnToPayAsync([FromBody] ApplySalesReturnAsCreditDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _salesReturnUsageService.ApplySalesReturnAsCreditAsync(dto);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = result.Message ?? NotifiAndAlertsResources.SaveFailed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = result.Message ?? NotifiAndAlertsResources.SavedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        [HttpPost("refund-to-customer")]
        [Authorize]
        public async Task<IActionResult> RefundFromSupplierAsync([FromBody] RefundToCustomerDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _salesReturnUsageService.RefundToCustomerAsync(dto);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = result.Message ?? NotifiAndAlertsResources.SaveFailed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = result.Message ?? NotifiAndAlertsResources.SavedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
