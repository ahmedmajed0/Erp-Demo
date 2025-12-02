using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Inventory.InventoryCount;
using BL.Contracts.Services.Warehouse;
using BL.Services.Warehouse;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Product;
using Shared.GeneralModels.ResultModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Inventory.InventoryCount
{
    [Area("Dashboard")]
    public class InventoryCountsController : DashboardController
    {
        private readonly IWarehouseService _warehouseService;
        private readonly IInventoryCountService _inventoryCountService;
        private readonly IInventoryCountDetailService _inventoryCountDetailService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly IVwInventoryCountService _vwInventoryCountService;
        private readonly IVwInventoryCountDetailService _vwInventoryCountDetailService;

        public InventoryCountsController(
            IWarehouseService warehouseService,
            IInventoryCountService inventoryCountService,
            IInventoryCountDetailService inventoryCountDetailService,
            IChartOfAccountService chartOfAccountService,
            IVwInventoryCountService vwInventoryCountService,
            IVwInventoryCountDetailService vwInventoryCountDetailService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _warehouseService = warehouseService;
            _inventoryCountService = inventoryCountService;
            _inventoryCountDetailService = inventoryCountDetailService;
            _chartOfAccountService = chartOfAccountService;
            _vwInventoryCountService = vwInventoryCountService;
            _vwInventoryCountDetailService = vwInventoryCountDetailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                InventoryCountFormDto dto = new InventoryCountFormDto();
                dto = await _inventoryCountService.FindWithDetailsByIdAsyn(id, CurrentOrganizationId);
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> View(Guid? id)
        {
            try
            {
                if (id == null || id == Guid.Empty)
                {
                    return NotFound();
                }

                InventoryCountWithDetailsDto dto = new InventoryCountWithDetailsDto();
                dto.InventoryCount = await _vwInventoryCountService.FindByIdAsync(id.Value);
                dto.Items = await _vwInventoryCountDetailService.GetAllAsync(id.Value);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(InventoryCountFormDto dto, string submitAction)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lookup data before returning the view
                dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);
                dto.Accounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
                
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _inventoryCountService.InventoryCountHandlerAsync(dto, CurrentOrganizationId, GuidUserId, submitAction);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            // If we reach here, something failed; repopulate lookup data before redisplaying form
            dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);
            dto.Accounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
            
            return View(nameof(Details), dto);
        }


        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var result = await _inventoryCountService.DeleteAsync(id, GuidUserId);
                if (result)
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.DeletedSuccessfully;
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
            }

            return RedirectToAction("Index");
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Save(ProductFormDto dto)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        TempData["ErrorMessage"] = ValidationResources.ValidationError;
        //        return View(nameof(Details), dto);
        //    }

        //    try
        //    {
        //        var result = (dto.Product.Id == Guid.Empty)
        //                    ? await _productService.CreateAsync(dto, CurrentOrganizationId, GuidUserId)
        //                    : await _productService.UpdateAsync(dto, CurrentOrganizationId, GuidUserId);

        //        if (result.Success)
        //        {
        //            TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
        //            return Redirect("~/Dashboard/Products/Index");
        //        }
        //        else
        //            TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
        //    }

        //    dto.Units = await _unitService.GetAllAsync(CurrentOrganizationId);
        //    dto.Categories = await _categoriesService.GetAllAsync(CurrentOrganizationId);
        //    dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);

        //    return View(nameof(Details), dto);
        //}
    }
}
