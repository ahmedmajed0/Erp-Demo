using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Subscription;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using BL.Services.Subscription;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Warehouse;
using System.Threading.Tasks;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Warehouse
{
    [Area("Dashboard")]
    public class WarehousesController : DashboardController
    {
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly IWarehouseService _warehouseService;
        public WarehousesController(
            IChartOfAccountService chartOfAccountService,
            ISubscriptionService subscriptionService,
            IWarehouseService warehouseService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _chartOfAccountService = chartOfAccountService;
            _subscriptionService = subscriptionService;
            _warehouseService = warehouseService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var chartOfAccounts = await _warehouseService.GetAllAsync(CurrentOrganizationId);
                return View(chartOfAccounts);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                // here chck if he reached the max number of warehouses or not
                WarehouseFormDto dto = new WarehouseFormDto();
                dto.AllAccounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
                if (id == null)
                    return View(dto);

                dto.Warehouse = await _warehouseService.FindByIdAsync(id ?? Guid.Empty);
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(WarehouseFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.AllAccounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var canAddNewWarehouse = await _subscriptionService.ClientCanAddNewWarehouseAsync(CurrentOrganizationId, GuidUserId);
                if(!canAddNewWarehouse.Success)
                {
                    TempData["ErrorMessage"] = canAddNewWarehouse.Message;
                    return Redirect("~/Dashboard/Warehouses/Index");
                }

                var result = await _warehouseService.SaveAsync(dto.Warehouse, CurrentOrganizationId, GuidUserId);
                if (result)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/Warehouses/Index");
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            dto.AllAccounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
            return View(nameof(Details), dto);
        }
    }
}
