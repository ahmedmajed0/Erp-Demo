using BL.Contracts.Services.Purchase.Supplier;
using Common.Enumerations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.Supplier;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Purchase.Supplier
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : DashboardController
    {
        private readonly ISupplierService _supplierService;
        private readonly ISupplierBalanceQueryService _supplierBalanceQueryService;
        public SuppliersController(
            ISupplierService supplierService,
            Serilog.ILogger logger,
            ISupplierBalanceQueryService supplierBalanceQueryService)
            : base(logger)
        {
            _supplierService = supplierService;
            _supplierBalanceQueryService = supplierBalanceQueryService;
        }

        /// <summary>
        /// Searches suppliers with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] SupplierSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                if (!string.IsNullOrWhiteSpace(criteria.SearchTerm))
                {
                    if (string.IsNullOrWhiteSpace(criteria.Name))
                        criteria.Name = criteria.SearchTerm;
                    if (string.IsNullOrWhiteSpace(criteria.ReferenceCode))
                        criteria.ReferenceCode = criteria.SearchTerm;
                }


                var result = await _supplierBalanceQueryService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwSupplierWithBalanceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwSupplierWithBalanceDto>>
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
        /// Activate  Supplier status.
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

                var result = await _supplierService.ChangeActivationStatusAsync(id, ActivationStatus.Active);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.FailedAlert
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = ErpResources.SupplierActiveMesaage
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Activate  Supplier status.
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

                var result = await _supplierService.ChangeActivationStatusAsync(id, ActivationStatus.Inactive);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.FailedAlert
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = ErpResources.SupplierInactiveMessage
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Retrieves all Suppliers.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAsync()
        {
            try
            {
                var suppliers = await _supplierService.GetAllAsync();
                return Ok(new ResponseModel<IEnumerable<SupplierDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = suppliers
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Retrieves a Supplier by ID.
        /// </summary>
        /// <param name="id">The ID of the category.</param>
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

                var category = await _supplierService.FindByIdAsync(id);
                if (category == null)
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<SupplierDto>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = category
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
