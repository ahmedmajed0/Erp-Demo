using BL.Contracts.Services.Purchase.PurchaseInvoice;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Purchase.PurchaseInvoice
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseInvoicesController : DashboardController
    {
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IVwPurchaseInvoiceService _vwPurchaseInvoiceService;
        public PurchaseInvoicesController(
            IPurchaseInvoiceService purchaseInvoiceService,
            IVwPurchaseInvoiceService vwPurchaseInvoiceService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _purchaseInvoiceService = purchaseInvoiceService;
            _vwPurchaseInvoiceService = vwPurchaseInvoiceService;
        }


        /// <summary>
        /// Searches purchase invoices with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] PurchaseSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwPurchaseInvoiceService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseInvoiceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseInvoiceDto>>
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
        /// Searches purchase invoices with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search-by-supplierId")]
        public async Task<IActionResult> SearchBySupplierIdAsync([FromQuery] PurchaseSearchDto criteria)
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

                var result = await _vwPurchaseInvoiceService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseInvoiceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwPurchaseInvoiceDto>>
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
        /// Get  Invoices By Supplier Id.
        /// </summary>
        [HttpPost("supplier-invoices/{supplierId}")]
        public async Task<IActionResult> SupplierInvoices([FromBody] Guid supplierId)
        {
            try
            {
                if (supplierId == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _purchaseInvoiceService.GetUnPaidInvoicesBySupplierIdAsync(supplierId);
                if (result == null || !result.Any())
                {
                    return Ok(new ResponseModel<IEnumerable<PurchaseInvoiceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<IEnumerable<PurchaseInvoiceDto>>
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
        /// Approve a purchase invoice by ID.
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

                var result = await _purchaseInvoiceService.ApproveAsync(id);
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
        /// Deletes a purchase invoice by ID.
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

                var success = await _purchaseInvoiceService.DeleteAsync(id);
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
