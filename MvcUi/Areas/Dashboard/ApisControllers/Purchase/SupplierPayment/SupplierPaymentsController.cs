using BL.Contracts.Services.Purchase.SupplierPayment;
using BL.Services.Purchase.SupplierPayment;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.SupplierPayments;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Purchase.SupplierPayment
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierPaymentsController : DashboardController
    {
        private readonly IVwSupplierPaymentService _vwSupplierPaymentService;
        private readonly ISupplierPaymentService _supplierPaymentService;
        private readonly ISupplierPaymentDocumentService _supplierPaymentDocumentService;

        public SupplierPaymentsController(
            IVwSupplierPaymentService vwSupplierPaymentService,
            ISupplierPaymentService supplierPaymentService,
            Serilog.ILogger logger,
            ISupplierPaymentDocumentService supplierPaymentDocumentService)
            : base(logger)
        {
            _vwSupplierPaymentService = vwSupplierPaymentService;
            _supplierPaymentService = supplierPaymentService;
            _supplierPaymentDocumentService = supplierPaymentDocumentService;
        }

        /// <summary>
        /// Searches supplier payment vouchers with pagination and filtering.
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] SupplierPaymentSearchDto criteria)
        {
            try
            {
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwSupplierPaymentService.GetPageAsync(criteria);

                if (result == null || result.Items == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwSupplierPaymentDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwSupplierPaymentDto>>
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
        /// Searches supplier payment vouchers with pagination and filtering.
        /// </summary>
        [HttpGet("search-by-supplierId")]
        public async Task<IActionResult> SearchBySupplierIdAsync([FromQuery] SupplierPaymentSearchDto criteria)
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

                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwSupplierPaymentService.GetPageAsync(criteria);

                if (result == null || result.Items == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwSupplierPaymentDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwSupplierPaymentDto>>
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

        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadSupplierPayment(Guid id)
        {
            try
            {
                var result = await _supplierPaymentDocumentService.GeneratePdfAsync(id);
                return File(result.PdfBytes, result.ContentType, result.FileName);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Deletes a SupplierPayment by ID.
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

                var success = await _supplierPaymentService.DeleteAsync(id);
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
