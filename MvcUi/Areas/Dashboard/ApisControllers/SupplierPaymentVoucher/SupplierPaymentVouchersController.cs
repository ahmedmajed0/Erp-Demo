using BL.Contracts.Services.SupplierPaymentVoucher;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.SupplierPaymentVoucher
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierPaymentVouchersController : DashboardController
    {
        private readonly IVwSupplierPaymentService _vwSupplierPaymentService;
        private readonly ISupplierPaymentVoucherService _supplierPaymentVoucherService;

        public SupplierPaymentVouchersController(
            IVwSupplierPaymentService vwSupplierPaymentService,
            ISupplierPaymentVoucherService supplierPaymentVoucherService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _vwSupplierPaymentService = vwSupplierPaymentService;
            _supplierPaymentVoucherService = supplierPaymentVoucherService;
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

                var success = await _supplierPaymentVoucherService.DeleteAsync(id);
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
