using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Warehouse;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Inventory;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Product
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : DashboardController
    {
        private readonly IProductService _productService;
        private readonly IVwProductService _vwProductService;
        private readonly ISpGetProductService _spGetProductService;
        private readonly IVwInventoryProductService _vwInventoryProductService;

        public ProductsController(
            IProductService productService,
            IVwProductService vwProductService,
            Serilog.ILogger logger,
            IVwInventoryProductService vwInventoryProductService,
            ISpGetProductService spGetProductService)
            : base(logger)
        {
            _productService = productService;
            _vwProductService = vwProductService;
            _vwInventoryProductService = vwInventoryProductService;
            _spGetProductService = spGetProductService;

        }

        /// <summary>
        /// Retrieves a products by warehouseId.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAsync(Guid warehouseId)
        {
            try
            {


                var units = await _vwInventoryProductService.GetAllByWarehouseIdAsync(warehouseId);
                if (units == null || !units.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<VwInventoryProductDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = units
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }



        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] ProductSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _spGetProductService.GetPageAsync(criteria);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Deletes a product by ID.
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

                var success = await _productService.DeleteAsync(id);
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
