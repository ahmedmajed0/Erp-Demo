using DAL.Models;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Supplier
{
    public interface IVwSupplierWithBalanceService
    {
        Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto searchModel);
    }
}
