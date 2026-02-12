using BL.Contracts.GeneralService.Permission;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Organization;
using BL.Services.Customer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Customer;
using Shared.DTOs.Customer.SearchDto;
using Shared.DTOs.Organization;
using Shared.DTOs.Tax;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Organization
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationRolesController : DashboardController
    {
        private readonly IVwOrganizationRoleService _vwOrganizationRoleService;
        private readonly IOrganizationPermissionService _rolePermissionService;

        public OrganizationRolesController(
            IVwOrganizationRoleService vwOrganizationRoleService,
            IOrganizationPermissionService rolePermissionService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _vwOrganizationRoleService = vwOrganizationRoleService;
            _rolePermissionService = rolePermissionService;
        }

        /// <summary>
        /// Retrieves organization roles.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAsync()
        {
            try
            {


                var taxes = await _vwOrganizationRoleService.GetAllAsync();
                if (taxes == null || !taxes.Any())
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });

                return Ok(new ResponseModel<IEnumerable<VwOrganizationRoleDto>>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = taxes
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Searches organization roles with pagination and filtering.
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


                var result = await _vwOrganizationRoleService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwOrganizationRoleDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwOrganizationRoleDto>>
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

        [HttpPost("delete")]
        public async Task<IActionResult> DeleteAsync([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var success = await _rolePermissionService.DeleteRoleAsync(id);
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
