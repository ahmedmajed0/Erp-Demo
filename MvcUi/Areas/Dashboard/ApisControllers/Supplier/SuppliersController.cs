using BL.Contracts.Services.Category;
using BL.Contracts.Services.Supplier;
using BL.Services.Category;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Category;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.SearchDto;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Supplier
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : DashboardController
    {
        private readonly ISupplierService _supplierService;
        private readonly ISpGetSupplierWithBalanceService _spGetSupplierWithBalanceService;
        public SuppliersController(
            ISupplierService supplierService,
            ISpGetSupplierWithBalanceService spGetSupplierWithBalanceService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _supplierService = supplierService;
            _spGetSupplierWithBalanceService = spGetSupplierWithBalanceService;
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


                var result = await _spGetSupplierWithBalanceService.GetPageAsync(criteria, CurrentOrganizationId);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<SpGetSupplierWithBalanceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<SpGetSupplierWithBalanceDto>>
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
