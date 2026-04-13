using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.Supplier;
using Shared.GeneralModels.PaginationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.Supplier
{
    public interface ISupplierBalanceQueryService
    {
        Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto searchModel);
        Task<VwSupplierWithBalanceDto> GetSupplierWithBalanceByIdAsync(Guid supplierId);

        Task<SpSupplierFinancialSummaryDto> GetFinancialSummaryAsync(Guid supplierId);
    }
}
