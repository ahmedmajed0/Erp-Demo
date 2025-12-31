using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IPurchaseReturnService : IBaseService<TbPurchaseReturn, PurchaseReturnDto>
    {
        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> PurchaseReturnHandlerAsync(PurchaseReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction);

        //Custom
        Task<PurchaseReturnDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();

        Task<PurchaseReturnFormDto> PrepareInvoiceForReturnAsync(Guid invoiceId);
    }
}
