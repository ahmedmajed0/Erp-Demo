using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using DAL.Models;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesReturn;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnService : IBaseService<TbSalesReturn, SalesReturnDto>
    {
        Task<PaginatedDataModel<SalesReturnDto>> GetPageAsync(SalesSearchDto criteriaModel);

        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> SalesReturnHandlerAsync(SalesReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction);

        //Custom
        Task<SalesReturnDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();

        Task<SalesReturnFormDto> PrepareInvoiceForReturnAsync(Guid invoiceId);
    }
}
