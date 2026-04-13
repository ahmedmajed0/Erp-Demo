using BL.Contracts.Services.Sales.Customer;
using Common.Enumerations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.Customer;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Sales.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : DashboardController
    {
        private readonly ICustomerService _customerService;
        private readonly ICustomerBalanceQueryService _customerBalanceQueryService;

        public CustomersController(
            ICustomerService customerService,
            Serilog.ILogger logger,
            ICustomerBalanceQueryService customerBalanceQueryService)
            : base(logger)
        {
            _customerService = customerService;
            _customerBalanceQueryService = customerBalanceQueryService;
        }

        /// <summary>
        /// Searches customers with balance with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] CustomerSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;


                var result = await _customerBalanceQueryService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwCustomersWithBalanceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwCustomersWithBalanceDto>>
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
        /// Activate  Customer status.
        /// </summary>
        [HttpPost("activate")]
        public async Task<IActionResult> ActivateAsync([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _customerService.ChangeActivationStatusAsync(id, ActivationStatus.Active);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.FailedAlert
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = ErpResources.CustomerActivatedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Activate  Customer status.
        /// </summary>
        [HttpPost("deactivate")]
        public async Task<IActionResult> DeactivateAsync([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _customerService.ChangeActivationStatusAsync(id, ActivationStatus.Inactive);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.FailedAlert
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = ErpResources.CustomerDeactivatedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Retrieves all Customers.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var customers = await _customerService.GetAllAsync();
                return Ok(new ResponseModel<IEnumerable<CustomerDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = customers
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Retrieves a Customer by ID.
        /// </summary>
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var customer = await _customerService.FindByIdAsync(id);
                if (customer == null)
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<CustomerDto>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = customer
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
