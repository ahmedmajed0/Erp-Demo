using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Subscription;
using BL.Contracts.Services.Warehouse;
using BL.Contracts.Services.Warehouse.WarehouseTransfer;
using Common.Enumerations.Transfer;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.GeneralModels.ResultModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Warehouse
{
    [Area("Dashboard")]
    public class WarehouseTransfersController : DashboardController
    {
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly IProductService _productService;
        private readonly IWarehouseTransferService _warehouseTransferService;
        private readonly IWarehouseService _warehouseService;
        public WarehouseTransfersController(
            IChartOfAccountService chartOfAccountService,
            IProductService productService,
            IWarehouseTransferService warehouseTransferService,
            IWarehouseService warehouseService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _chartOfAccountService = chartOfAccountService;
            _productService = productService;
            _warehouseTransferService = warehouseTransferService;
            _warehouseService = warehouseService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                // here chck if he reached the max number of warehouses or not
                WarehouseTransferFormDto dto = new WarehouseTransferFormDto();
                dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);
                dto.Products = await _productService.GetAllAsync(CurrentOrganizationId);

                if (id != Guid.Empty && id != null)
                {
                    var transferWtihItems = await _warehouseTransferService.GetTransferWithItemsAsync(id.Value, CurrentOrganizationId);
                    dto.WarehouseTransfer = transferWtihItems.WarehouseTransfer;
                    dto.Items = transferWtihItems.Items;
                }

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WarehouseTransferFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);
                dto.Products = await _productService.GetAllAsync(CurrentOrganizationId);
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = new OperationResult();

                if (dto.WarehouseTransfer.Status == TransferStatus.InProgress)
                    result = await _warehouseTransferService.CreateAsync(dto, CurrentOrganizationId, GuidUserId);
                else
                    result = await _warehouseTransferService.CreateAndReceiveAsync(dto, CurrentOrganizationId, GuidUserId);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/WarehouseTransfers/Index");
                }
                else
                    TempData["ErrorMessage"] = result.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);
            dto.Products = await _productService.GetAllAsync(CurrentOrganizationId);
            return View(nameof(Details), dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Receive(Guid transferId)
        {


            try
            {
                var result = await _warehouseTransferService.ReceiveAsync(transferId, CurrentOrganizationId, GuidUserId);


                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/Warehouses/Index");
                }
                else
                    TempData["ErrorMessage"] = result.Message;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            return View(nameof(Index));
        }
    }
}
