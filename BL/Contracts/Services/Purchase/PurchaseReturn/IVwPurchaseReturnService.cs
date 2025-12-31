using DAL.Models;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IVwPurchaseReturnService
    {
        Task<PaginatedDataModel<VwPurchaseReturnDto>> GetPageAsync(PurchaseReturnSearchDto criteriaModel);
    }
}
