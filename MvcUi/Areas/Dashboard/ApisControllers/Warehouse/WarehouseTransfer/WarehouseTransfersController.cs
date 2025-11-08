using BL.Contracts.Services.Warehouse;
using BL.Contracts.Services.Warehouse.WarehouseTransfer;
using BL.Services.Warehouse;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Warehouse;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.DTOs.Warehouse.WarehouseTransfer.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.SearchCriteriaModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Warehouse.WarehouseTransfer
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseTransfersController : DashboardController
    {
        private readonly IWarehouseTransferService _warehouseTransferService;
        private readonly IVwWarehouseTransferService _vwWarehouseTransferService;
        public WarehouseTransfersController(
            IWarehouseTransferService warehouseTransferService,
            IVwWarehouseTransferService vwWarehouseTransferService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _warehouseTransferService = warehouseTransferService;
            _vwWarehouseTransferService = vwWarehouseTransferService;

        }

        /// <summary>
        /// Retrieves a Transfers.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAsync()
        {
            try
            {


                var transfers = await _vwWarehouseTransferService.GetAllAsync(CurrentOrganizationId);
                if (transfers == null || !transfers.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<VwWarehouseTransferDto>>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.DataRetrieved,
                    Data = transfers
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        /// <summary>
        /// Searches Transfers with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] TransferSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwWarehouseTransferService.GetPageAsync(criteria, CurrentOrganizationId);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwWarehouseTransferDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwWarehouseTransferDto>>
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
        /// Deletes a Warehous by ID.
        /// </summary>
        [HttpPost("receive")]
        public async Task<IActionResult> Receive([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _warehouseTransferService.ReceiveAsync(id,CurrentOrganizationId, GuidUserId);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = ErpResources.Transfer_Received_Failed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = ErpResources.Transfer_Received_Success
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

    }
}
