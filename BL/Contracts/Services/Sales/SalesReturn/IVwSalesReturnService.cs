using DAL.Models;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.SearchDto;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface IVwSalesReturnService
    {
        Task<PaginatedDataModel<VwSalesReturnDto>> GetPageAsync(SalesSearchDto criteriaModel);
    }
}
