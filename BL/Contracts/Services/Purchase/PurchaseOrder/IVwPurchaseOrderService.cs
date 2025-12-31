using DAL.Models;
using Shared.DTOs.Category;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.SearchDto;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IVwPurchaseOrderService
    {
        Task<PaginatedDataModel<VwPurchaseOrderDto>> GetPageAsync(PurchaseSearchDto criteriaModel);
    }
}
