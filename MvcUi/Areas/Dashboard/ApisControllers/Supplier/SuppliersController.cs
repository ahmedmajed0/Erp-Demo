using BL.Contracts.Services.Category;
using BL.Contracts.Services.Supplier;
using BL.Services.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Category;
using Shared.DTOs.Supplier;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Supplier
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : DashboardController
    {
        private readonly ISupplierService _supplierService;
        public SuppliersController(
            ISupplierService supplierService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _supplierService = supplierService;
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
