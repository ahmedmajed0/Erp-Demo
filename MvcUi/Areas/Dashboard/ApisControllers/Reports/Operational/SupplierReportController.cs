using BL.Contracts.Services.Reports.Operational.Supplier;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Reports.Operational.Supplier;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Reports.Operational
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierReportController : DashboardController
    {
        private readonly ISupplierReportService _supplierReportService;

        public SupplierReportController(
            ISupplierReportService supplierReportService,
            Serilog.ILogger logger) : base(logger)
        {
            _supplierReportService = supplierReportService;
        }

        [HttpGet("get-kpis")]
        public async Task<IActionResult> GetKpisAsync()
        {
            try
            {
                var kpis = await _supplierReportService.GetKpisAsync();
                if (kpis == null)
                {
                    return NotFound(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.NoDataFound
                    });
                }

                return Ok(new ResponseModel<SpSupplierBalanceReportKpiDto>
                {
                    Success = true,
                    Message = GetResource<NotifiAndAlertsResources>(nameof(NotifiAndAlertsResources.DataRetrieved)),
                    Data = kpis
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] BaseSearchCriteriaModel criteria)
        {
            try
            {
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _supplierReportService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<SpSupplierBalanceReportDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<SpSupplierBalanceReportDto>>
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
    }
}
