using DAL.Models;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Supplier
{
    public interface ISpGetSupplierWithBalanceService
    {
        Task<PaginatedDataModel<SpGetSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto searchModel, Guid organizationId);
    }
}
