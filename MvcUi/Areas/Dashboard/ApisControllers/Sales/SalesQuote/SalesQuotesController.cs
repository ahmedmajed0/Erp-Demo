using BL.Contracts.Services.Sales.SalesQuote;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.SalesQuote;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels;
using Shared.GeneralModels.PaginationModels;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.ApisControllers.Sales.SalesQuote
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesQuotesController : DashboardController
    {
        private readonly ISalesQuoteService _salesQuoteService;
        private readonly ISalesQuoteDocumentService _salesQuoteDocumentServic;
        public SalesQuotesController(
            Serilog.ILogger logger,
            ISalesQuoteService salesQuoteService,
            ISalesQuoteDocumentService salesQuoteDocumentServic)
            : base(logger)
        {
            _salesQuoteService = salesQuoteService;
            _salesQuoteDocumentServic = salesQuoteDocumentServic;
        }


        /// <summary>
        /// Searches sales quotes with pagination and filtering.
        /// </summary>
        /// <param name="criteria">Search criteria including pagination parameters.</param>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] SalesQuoteSearchDto criteria)
        {
            try
            {
                // Validate and set default pagination values
                criteria.PageNumber = criteria.PageNumber < 1 ? 1 : criteria.PageNumber;
                criteria.PageSize = criteria.PageSize < 1 || criteria.PageSize > 100 ? 10 : criteria.PageSize;

                var result = await _salesQuoteService.GetPageAsync(criteria);

                if (result == null || !result.Items.Any())
                {
                    return Ok(new ResponseModel<PaginatedDataModel<SalesQuoteDto>>
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.NoDataFound,
                        Data = result
                    });
                }

                return Ok(new ResponseModel<PaginatedDataModel<SalesQuoteDto>>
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
        /// Approve a sales quote by ID.
        /// </summary>
        [HttpPost("approve")]
        public async Task<IActionResult> Approve([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _salesQuoteService.ApproveAsync(id);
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
        /// Download pdf for  sales quote by ID.
        /// </summary>
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadPurchaseOrder(Guid id)
        {
            try
            {
                var result = await _salesQuoteDocumentServic.GeneratePdfAsync(id);
                return File(result.PdfBytes, result.ContentType, result.FileName);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        /// <summary>
        /// Convert Sales Quote To Sales Invoice  by  ID.
        /// </summary>
        [HttpPost("ConvertToSalesInvoice")]
        public async Task<IActionResult> ConvertToSalesInvoiceInvoice([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var result = await _salesQuoteService.ConvertToInvoiceAsync(id);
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
        /// Deletes a sales quote by ID.
        /// </summary>
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest(new ResponseModel<string>
                    {
                        Success = false,
                        Message = NotifiAndAlertsResources.InvalidInputAlert
                    });

                var success = await _salesQuoteService.DeleteAsync(id);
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
