using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseInvoice;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceService : IBaseService<TbPurchaseInvoice, PurchaseInvoiceDto>
    {
        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> PurchaseInvoiceHandlerAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<IEnumerable<PurchaseInvoiceDto>> GetUnPaidInvoicesBySupplierIdAsync(Guid supplierId);

        //Custom
        Task<PurchaseInvoiceDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();
    }
}
