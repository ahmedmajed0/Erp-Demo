using BL.Contracts.Services.Product;
using BL.Services.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.SearchCriteriaModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Product
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : DashboardController
    {
        private readonly IProductService _productService;
        private readonly IVwProductService _vwProductService;
        public ProductsController(
            IProductService productService,
            IVwProductService vwProductService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _productService = productService;
            _vwProductService = vwProductService;
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] ProductSearchDto criteria)
       {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwProductService.GetPageWithExtrasAsync(criteria, CurrentOrganizationId);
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

                var success = await _productService.DeleteAsync(id, GuidUserId);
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
