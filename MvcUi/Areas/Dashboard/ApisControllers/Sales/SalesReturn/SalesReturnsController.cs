using BL.Contracts.Services.Sales.SalesReturn;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Sales.SalesReturn
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReturnsController : DashboardController
    {
        private readonly ISalesReturnService _salesReturnService;
        private readonly IVwSalesReturnService _vwSalesReturnService;
        public SalesReturnsController(
            ISalesReturnService salesReturnService,
            Serilog.ILogger logger,
            IVwSalesReturnService vwSalesReturnService)
            : base(logger)
        {
            _salesReturnService = salesReturnService;
            _vwSalesReturnService = vwSalesReturnService;
        }


        /// <summary>
        /// Searches sales Returns with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] SalesSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwSalesReturnService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwSalesReturnDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwSalesReturnDto>>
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
        /// Searches sales returns by customer ID with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including customer ID and pagination parameters.</param>
        [HttpGet("search-by-customerId")]
        public async Task<IActionResult> SearchByCustomerIdAsync([FromQuery] SalesSearchDto criteria)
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
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwSalesReturnService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwSalesReturnDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwSalesReturnDto>>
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
        /// Approve a sales return by ID.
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

                var result = await _salesReturnService.ApproveAsync(id);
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
