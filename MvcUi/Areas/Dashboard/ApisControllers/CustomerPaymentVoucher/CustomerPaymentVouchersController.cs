using BL.Contracts.Services.CustomerPaymentVoucher;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.CustomerPaymentVoucher.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.CustomerPaymentVoucher
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerPaymentVouchersController : DashboardController
    {
        private readonly IVwCustomerPaymentService _vwCustomerPaymentService;
        private readonly ICustomerPaymentVoucherService _customerPaymentVoucherService;

        public CustomerPaymentVouchersController(
            IVwCustomerPaymentService vwCustomerPaymentService,
            ICustomerPaymentVoucherService customerPaymentVoucherService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _vwCustomerPaymentService = vwCustomerPaymentService;
            _customerPaymentVoucherService = customerPaymentVoucherService;
        }

        /// <summary>
        /// Searches customer payment vouchers with pagination and filtering.
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] CustomerPaymentSearchDto criteria)
        {
            try
            {
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwCustomerPaymentService.GetPageAsync(criteria);

                if (result == null || result.Items == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwCustomerPaymentDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwCustomerPaymentDto>>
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
        /// Searches customer payment vouchers by customer ID with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including customer ID and pagination parameters.</param>
        [HttpGet("search-by-customerId")]
        public async Task<IActionResult> SearchByCustomerIdAsync([FromQuery] CustomerPaymentSearchDto criteria)
        {
            try
            {
                if (criteria.CustomerId == null || criteria.CustomerId == Guid.Empty)
                {
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });
                }
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwCustomerPaymentService.GetPageAsync(criteria);

                if (result == null || result.Items == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwCustomerPaymentDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwCustomerPaymentDto>>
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
        /// Deletes a Customer Payment by ID.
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

                var success = await _customerPaymentVoucherService.DeleteAsync(id);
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
