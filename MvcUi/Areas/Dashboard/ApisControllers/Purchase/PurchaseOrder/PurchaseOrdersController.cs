using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.Search;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Purchase.PurchaseOrder
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrdersController : DashboardController
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IPurchaseOrderDocumentService _purchaseOrderDocumentService;


        public PurchaseOrdersController(
            Serilog.ILogger logger,
            IPurchaseOrderService purchaseOrderService,
            IPurchaseOrderDocumentService purchaseOrderDocumentService)
            : base(logger)
        {
            _purchaseOrderService = purchaseOrderService;
            _purchaseOrderDocumentService = purchaseOrderDocumentService;
        }


        /// <summary>
        /// Searches purchase orders with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] PurchaseOrderSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _purchaseOrderService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<PurchaseOrderDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<PurchaseOrderDto>>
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
        /// Approve a purchase order by ID.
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

                var result = await _purchaseOrderService.ApproveAsync(id);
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



        /// <summary>
        /// Download pdf for  purchase order by ID.
        /// </summary>
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadPurchaseOrder(Guid id)
        {
            try
            {
                var result = await _purchaseOrderDocumentService.GeneratePdfAsync(id);
                return File(result.PdfBytes, result.ContentType, result.FileName);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Convert Po To Purchase Invoice  by purchase order ID.
        /// </summary>
        [HttpPost("ConvertToPurchaseInvoice")]
        public async Task<IActionResult> ConvertToPurchaseInvoice([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _purchaseOrderService.ConvertToInvoiceAsync(id);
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

        /// <summary>
        /// Deletes a purchase order by ID.
        /// </summary>
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var success = await _purchaseOrderService.DeleteAsync(id);
                if (!success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.DeleteFailed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.DeletedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
