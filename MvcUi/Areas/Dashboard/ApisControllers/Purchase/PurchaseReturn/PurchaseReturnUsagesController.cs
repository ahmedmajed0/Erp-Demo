using BL.Contracts.Services.Purchase.PurchaseReturn;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Tax;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Purchase.PurchaseReturn
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseReturnUsagesController : DashboardController
    {
        private readonly IPurchaseReturnUsageService _purchaseReturnUsageService;
        public PurchaseReturnUsagesController(
            IPurchaseReturnUsageService purchaseReturnUsageService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _purchaseReturnUsageService = purchaseReturnUsageService;
        }


        /// <summary>
        /// Uses purchase return to pay/offset an invoice.
        /// استخدام المرتجع لدفع/خصم الفاتورة
        /// </summary>
        [HttpPost("use-return-to-pay")]
        [Authorize]
        public async Task<IActionResult> UseReturnToPayAsync([FromBody] ApplyPurchaseReturnAsCreditDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _purchaseReturnUsageService.ApplyPurchaseReturnAsCreditAsync(dto);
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

        /// <summary>
        /// Processes cash refund received from supplier for purchase return.
        /// معالجة استرداد نقدي من المورد للمرتجع
        /// </summary>
        [HttpPost("refund-from-supplier")]
        [Authorize]
        public async Task<IActionResult> RefundFromSupplierAsync([FromBody] RefundFromSupplierDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _purchaseReturnUsageService.RefundFromSupplierAsync(dto);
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
