using BL.Contracts.Services.Purchase.PurchaseReturn;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Purchase.PurchaseReturn
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseReturnsController : DashboardController
    {
        private readonly IPurchaseReturnService _purchaseReturnService;
        private readonly IVwPurchaseReturnService _vwPurchaseReturnService;
        public PurchaseReturnsController(
            IPurchaseReturnService purchaseReturnService,
            IVwPurchaseReturnService vwPurchaseReturnService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _purchaseReturnService = purchaseReturnService;
            _vwPurchaseReturnService = vwPurchaseReturnService;
        }


        /// <summary>
        /// Searches purchase Returns with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] PurchaseReturnSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwPurchaseReturnService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseReturnDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseReturnDto>>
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
        /// Searches purchase Returns with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search-by-supplierId")]
        public async Task<IActionResult> SearchBySupplierIdAsync([FromQuery] PurchaseReturnSearchDto criteria)
        {
            try
            {
                if (criteria.SupplierId == null || criteria.SupplierId == Guid.Empty)
                {
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });
                }

                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwPurchaseReturnService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseReturnDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseReturnDto>>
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
        /// Approve a purchase return by ID.
        /// </summary>
        [HttpPost("approve")]
        public async Task<IActionResult> Approve([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _purchaseReturnService.ApproveAsync(id);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = result.Message ?? NotifiAndAlertsResources.Failed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = result.Message ?? ErpResources.Approved
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
