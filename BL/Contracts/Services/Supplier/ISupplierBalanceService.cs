using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Supplier;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierBalanceService : IBaseService<TbSupplierBalance, SupplierBalanceDto>
    {
        Task<OperationResult> CreateInitialBalanceRecordAsync(Guid supplierId);
        Task<OperationResult> UpdateSupplierBalanceAsync(TbJournalEntryLine line);
        Task<SupplierBalanceDto> GetSupplierBalanceAsync(Guid supplierId);
    }
}
