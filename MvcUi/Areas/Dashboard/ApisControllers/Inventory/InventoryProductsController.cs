using BL.Contracts.Services.Category;
using BL.Contracts.Services.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Category;
using Shared.DTOs.Inventory;
using Shared.GeneralModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryProductsController : DashboardController
    {
        private readonly IVwInventoryProductService _vwInventoryProductService;
        public InventoryProductsController(
            IVwInventoryProductService vwInventoryProductService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _vwInventoryProductService = vwInventoryProductService;
        }


        /// <summary>
        /// Retrieves a inventory products by warehouse id .
        /// </summary>
        /// <param name="id">The ID of the warehouse.</param>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAsync(Guid id)
        {
            try
            {


                var invetoryProducts = await _vwInventoryProductService.GetAllByWarehouseIdAsync(id);
                if (invetoryProducts == null || !invetoryProducts.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<VwInventoryProductDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = invetoryProducts
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }
    }
}
