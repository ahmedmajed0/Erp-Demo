using BL.Contracts.Services.Base;
using Common.Enumerations.CommonEntities;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Supplier;
using Shared.DTOs.Supplier.Balance;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierBalanceService : IBaseService<TbSupplierBalance, SupplierBalanceDto>
    {
        Task<OperationResult> CreateInitialBalanceRecordAsync(Guid supplierId, decimal openingBalance = 0);
        Task<OperationResult> UpdateSupplierBalanceAsync(TbJournalEntryLine line);
        Task<OperationResult> AdjustSupplierBalanceAsync(AdjustSupplierBalanceDto adjustmentDto);
        Task<SupplierBalanceDto> GetSupplierBalanceAsync(Guid supplierId);
    }
}
