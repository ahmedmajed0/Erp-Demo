using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Warehouse;
using BL.Services.Inventory;
using BL.Services.Warehouse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.Warehouse;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using Ui.Areas.Client.Controllers.Base;
using static Shared.GeneralModels.Permissions.OrganizationPermissions;

namespace Ui.Areas.Dashboard.ApisControllers.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoriesController : DashboardController
    {
        private readonly IInventoryService _inventoryService;
        private readonly IVwWarehouseInventoryService _vwWarehouseInventoryService;
        public InventoriesController(
            IVwWarehouseInventoryService vwWarehouseInventoryService,
            IInventoryService inventoryService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _inventoryService = inventoryService;
            _vwWarehouseInventoryService = vwWarehouseInventoryService;
        }
        /// <summary>
        /// Searches categories with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] BaseSearchCriteriaModel criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _inventoryService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<InventoryDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<InventoryDto>>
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
        /// Adds or updates a Tax.
        /// </summary>
        [HttpPost("increase-quantity")]
        [Authorize]
        public async Task<IActionResult> IncreaseAsync([FromBody] EditInventoryQuantityDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var success = await _inventoryService.IncreaseQuantityAsync(dto);
                if (!success.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.SaveFailed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Adds or updates a Tax.
        /// </summary>
        [HttpPost("decrease-quantity")]
        [Authorize]
        public async Task<IActionResult> DecreaseAsync([FromBody] EditInventoryQuantityDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var success = await _inventoryService.DecreaseQuantityAsync(dto);
                if (!success.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.SaveFailed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Retrieves a Tax by ID.
        /// </summary>
        /// <param name="id">The ID of the Tax.</param>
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

                var category = await _inventoryService.FindByIdAsync(id);
                if (category == null)
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<InventoryDto>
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

        /// <summary>
        /// Retrieves a  invetories by product id
        /// </summary>
        [HttpGet("GetByProductId/{productId}")]
        public async Task<IActionResult> GetInventoryByProductIdAsync(Guid productId)
        {
            try
            {


                var units = await _vwWarehouseInventoryService.GetAllAsync(productId);
                if (units == null || !units.Any())
                    return Ok(new ResponseModel<string>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<VwWarehouseInventoryDto>>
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


        /// <summary>
        /// Retrieves a Inventory by Warehouse ID.
        /// </summary>
        /// <param name="id">The ID of the Tax.</param>
        [HttpGet("GetByWarehouseId")]
        [Authorize]
        public async Task<IActionResult> GetByWareHouseIdAsync([FromQuery] InvetoryWrehouseSearchDto searchDto)
        {
            try
            {
                if (searchDto == null)
                {
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });
                }

                var sourceWarehouseInventory = await _inventoryService.FindByWarehouseIdAsync(
                    searchDto.SourceWarehouseId,
                    searchDto.ProductId);

                var destinationWarehouseInventory = await _inventoryService.FindByWarehouseIdAsync(
                    searchDto.DestinationWarehouseId,
                    searchDto.ProductId);

                var dto = new TransferInvenoryQuantityDto
                {
                    SourceQuantity = sourceWarehouseInventory?.AvailableQuantity ?? 0,
                    DestinationQuantity = destinationWarehouseInventory?.AvailableQuantity ?? 0
                };


                if (dto.SourceQuantity == 0 && dto.DestinationQuantity == 0)
                {
                    return Ok(new ResponseModel<TransferInvenoryQuantityDto>
                    {
                        Success = true,
                        Message = ErpResources.WarehouseNoStockProduct,
                        Data = dto
                    });
                }


                if (dto.SourceQuantity == 0 || dto.DestinationQuantity == 0)
                {
                    return Ok(new ResponseModel<TransferInvenoryQuantityDto>
                    {
                        Success = true,
                        Message = ErpResources.WarehouseNoStockProduct,
                        Data = dto
                    });
                }


                return Ok(new ResponseModel<TransferInvenoryQuantityDto>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = dto
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Deletes a Tax by ID.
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

                var success = await _inventoryService.DeleteAsync(id);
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
