using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using DAL.Models;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesQuote;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Sales.SalesQuote;
using Shared.DTOs.Sales.SearchDto;
using Shared.DTOs.Tax;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface ISalesQuoteService : IBaseService<TbSalesQuote, SalesQuoteDto>
    {
        Task<PaginatedDataModel<SalesQuoteDto>> GetPageAsync(SalesSearchDto criteriaModel);

        Task<OperationResult> CreateSalesInvoiceFromQuoteAsync(Guid id);
        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> SalesQuoteHandlerAsync(SalesQuoteDto dto, List<IFormFile> attachments, SaveActionType submitAction);

        //Custom
        Task<SalesQuoteDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();
    }
}
