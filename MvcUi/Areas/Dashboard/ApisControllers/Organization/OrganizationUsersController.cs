using BL.Contracts.Services.Organization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Organization;
using Shared.DTOs.User.SearchDto;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using System.Linq;

namespace Ui.Areas.Dashboard.ApisControllers.Organization
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationUsersController : ControllerBase
    {
        private readonly IVwOrganizationUserService _vwOrganizationUserService;
        private readonly IOrganizationUserService _organizationUserService;

        public OrganizationUsersController(
            IVwOrganizationUserService vwOrganizationUserService,
            IOrganizationUserService organizationUserService)
        {
            _vwOrganizationUserService = vwOrganizationUserService;
            _organizationUserService = organizationUserService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] UserSearchDto criteria)
        {
            try
            {
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _vwOrganizationUserService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<VwOrganizationUserDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<VwOrganizationUserDto>>
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.DataRetrieved,
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseModel<string>
                {
                    Success = false,
                    Message = ex.Message
                });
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

                var result = await _organizationUserService.DeleteAsync(id);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = result.Message ?? NotifiAndAlertsResources.DeleteFailed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = result.Message ?? NotifiAndAlertsResources.DeletedSuccessfully
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ResponseModel<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
    }
}
