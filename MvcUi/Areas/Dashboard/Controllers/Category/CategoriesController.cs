using BL.Contracts.Services.Category;
using BL.Contracts.Services.Package;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Category;
using Shared.DTOs.Package;
using Shared.GeneralModels.SearchCriteriaModels;
using System.Threading.Tasks;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Category
{
    [Area("Dashboard")]
    [Authorize]
    public class CategoriesController : DashboardController
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(
            ICategoryService categoryService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _categoryService = categoryService;
        }
        public IActionResult Index()
        {
            return View();
        }

        //public IActionResult Index( BaseSearchCriteriaModel criteria)
        //{
        //    try
        //    {
        //        // Validate and set default pagination values
        //        criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
        //        criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

        //        var result = _categoryService.GetPage(criteria);
        //        return View(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return HandleException(ex);
        //    }
        //}

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                CategoryDto dto = new CategoryDto();
                if (id == null)
                    return View(dto);

                dto = await _categoryService.FindByIdAsync(id ?? Guid.Empty);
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
                var result = await _categoryService.DeleteAsync(id, GuidUserId);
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
        public async Task<IActionResult> Save(CategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _categoryService.SaveAsync(dto, CurrentOrganizationId,GuidUserId);
                if (result)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/Categories/Index");
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            return View(nameof(Details), dto);
        }
    }
}
