using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Customer;
using Domains.Entities.Supplier;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierBalanceService : IBaseService<TbSupplierBalance, SupplierBalanceDto>
    {
        Task<OperationResult> UpdateSupplierBalanceAsync(TbJournalEntryLine line);
        Task<SupplierBalanceDto> GetSupplierBalanceAsync(Guid supplierId);
    }
}
