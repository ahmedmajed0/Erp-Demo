using BL.Contracts.Services.Inventory.InventoryCount;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Product;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Inventory.InventoryCount
{
    public class InventoryCountsController : DashboardController
    {
        private readonly IInventoryCountService _inventoryCountService;

        public InventoryCountsController(
            IInventoryCountService inventoryCountService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _inventoryCountService = inventoryCountService;
        }

        public IActionResult Index()
        {
            return View();
        }

        //public async Task<IActionResult> Details(Guid? id, bool? isService = null)
        //{
        //    try
        //    {


        //        if (id == null)
        //        {
        //            // Initialize Product if null
        //            if (dto.Product == null)
        //            {
        //                dto.Product = new ProductDto();
        //            }

        //            // If creating new and isService parameter is provided, set it
        //            if (isService.HasValue)
        //            {
        //                dto.Product.IsService = isService.Value;
        //            }
        //            return View(dto);
        //        }

        //        return View(dto);
        //    }
        //    catch (Exception ex)
        //    {
        //        return HandleException(ex);
        //    }
        //}


        //public async Task<IActionResult> DeleteAsync(Guid id)
        //{
        //    try
        //    {
        //        var result = await _inventoryCountService.DeleteAsync(id, GuidUserId);
        //        if (result)
        //            TempData["SuccessMessage"] = NotifiAndAlertsResources.DeletedSuccessfully;
        //        else
        //            TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
        //    }

        //    return RedirectToAction("Index");
        //}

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
