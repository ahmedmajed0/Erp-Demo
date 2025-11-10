using BL.Contracts.Services.Category;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Unit;
using BL.Contracts.Services.Warehouse;
using BL.Services.Inventory;
using BL.Services.Warehouse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Organization;
using Shared.DTOs.Product;
using Shared.GeneralModels.ResultModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Product
{
    [Area("Dashboard")]
    [Authorize]
    public class ProductsController : DashboardController
    {
        private readonly IUnitService _unitService;
        private readonly IProductService _productService;
        private readonly IInventoryService _inventoryService;
        private readonly ICategoryService _categoriesService;
        private readonly IVwProductService _vwProductService;
        private readonly IWarehouseService _warehouseService;
        private readonly IInventoryTransactionService _inventoryTransactionService;
        private readonly IVwWarehouseInventoryService _vwWarehouseInventoryService;
        private readonly IVwInventoryTransactionService _vwInventoryTransactionService;
        public ProductsController(
            IUnitService unitService,
            IProductService productService,
            IInventoryService inventoryService,
            ICategoryService categoriesService,
            IVwProductService vwProductService,
            IWarehouseService warehouseService,
            IInventoryTransactionService inventoryTransactionService,
            IVwWarehouseInventoryService vwWarehouseInventoryService,
            IVwInventoryTransactionService vwInventoryTransactionService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _unitService = unitService;
            _productService = productService;
            _inventoryService = inventoryService;   
            _vwProductService = vwProductService;
            _warehouseService = warehouseService;
            _categoriesService = categoriesService;
            _inventoryTransactionService = inventoryTransactionService;
            _vwWarehouseInventoryService = vwWarehouseInventoryService;
            _vwInventoryTransactionService = vwInventoryTransactionService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Details(Guid? id, bool? isService = null)
        {
            try
            {
                ProductFormDto dto = new ProductFormDto();
                dto.Units = await _unitService.GetAllAsync(CurrentOrganizationId);
                dto.Categories = await _categoriesService.GetAllAsync(CurrentOrganizationId);
                dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);

                if (id == null)
                {
                    // Initialize Product if null
                    if (dto.Product == null)
                    {
                        dto.Product = new ProductDto();
                    }
                    
                    // If creating new and isService parameter is provided, set it
                    if (isService.HasValue)
                    {
                        dto.Product.IsService = isService.Value;
                    }
                    return View(dto);
                }

                dto.Product = await _productService.FindByIdAsync(id ?? Guid.Empty);
                dto.Inventories = (await _inventoryService.GetAllAsync(id ?? Guid.Empty, CurrentOrganizationId)).ToList();
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> View(Guid id)
        {
            try
            {
                ProductDetailsDto dto = new ProductDetailsDto();
                dto.Product = await _vwProductService.FindByIdAsync(id);
                dto.WarehouseInventories = await _vwWarehouseInventoryService.GetAllAsync(id, CurrentOrganizationId);
                //dto.InventoryTransactions = await _vwInventoryTransactionService.GetLast10Async(id, CurrentOrganizationId);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }



        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var result = await _productService.DeleteAsync(id, GuidUserId);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ProductFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Units = await _unitService.GetAllAsync(CurrentOrganizationId);
                dto.Categories = await _categoriesService.GetAllAsync(CurrentOrganizationId);
                dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);

                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = (dto.Product.Id == Guid.Empty) 
                            ? await _productService.CreateAsync(dto, CurrentOrganizationId, GuidUserId) 
                            : await _productService.UpdateAsync(dto, CurrentOrganizationId, GuidUserId);        

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/Products/Index");
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            dto.Units = await _unitService.GetAllAsync(CurrentOrganizationId);
            dto.Categories = await _categoriesService.GetAllAsync(CurrentOrganizationId);
            dto.Warehouses = await _warehouseService.GetAllAsync(CurrentOrganizationId);

            return View(nameof(Details), dto);
        }
    }
}
