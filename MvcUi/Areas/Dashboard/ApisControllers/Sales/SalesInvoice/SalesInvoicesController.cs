using BL.Contracts.Services.Sales.SalesInvoice;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Sales.SalesInvoice
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesInvoicesController : DashboardController
    {
        private readonly ISalesInvoiceService _salesInvoiceService;
        private readonly ISalesInvoiceDocumentService _salesInvoiceDocumentService;
        public SalesInvoicesController(
            ISalesInvoiceService salesInvoiceService,
            Serilog.ILogger logger,
            ISalesInvoiceDocumentService salesInvoiceDocumentService)
            : base(logger)
        {
            _salesInvoiceService = salesInvoiceService;
            _salesInvoiceDocumentService = salesInvoiceDocumentService;
        }


        /// <summary>
        /// Searches sales invoices with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] SalesInvoiceSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _salesInvoiceService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<SalesInvoiceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<SalesInvoiceDto>>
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
        /// Get unpaid  invoices by Customer Id. this will use in payment module
        /// </summary>
        [HttpGet("unpaid-by-customerId")]
        public async Task<IActionResult> GetUnpaidByCustomeIdAsync(Guid customerId)
        {
            try
            {
                if (customerId == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _salesInvoiceService.GetUnPaidInvoicesByCustomerIdAsync(customerId);
                if (result == null || !result.Any())
                {
                    return Ok(new ResponseModel<IEnumerable<SalesInvoiceDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<IEnumerable<SalesInvoiceDto>>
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
        /// Approve a sales invoice by ID.
        /// </summary>
        [HttpPost("approve")]
        public async Task<IActionResult> ApproveAsync([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _salesInvoiceService.ApproveAsync(id);
                if (!result.Success)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = result.Message ?? NotifiAndAlertsResources.Failed
                    });

                return Ok(new ResponseModel<string>
                {
                    Success = true,
                    Message = result.Message ?? ErpResources.Approved
                });
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Download pdf for  sales invoice by ID.
        /// </summary>
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadSalesInvoiceAsync(Guid id)
        {
            try
            {
                var result = await _salesInvoiceDocumentService.GeneratePdfAsync(id);
                return File(result.PdfBytes, result.ContentType, result.FileName);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }



        /// <summary>
        /// Deletes a sales invoice by ID.
        /// </summary>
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

                var success = await _salesInvoiceService.DeleteAsync(id);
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
