using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Purchase.Supplier;
using Shared.DTOs.Purchase.Supplier.Balance;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.Supplier
{
    public interface ISupplierBalanceService : IBaseService<TbSupplierBalance, SupplierBalanceDto>
    {
        Task<OperationResult> CreateInitialBalanceRecordAsync(Guid supplierId, decimal openingBalance = 0);
        Task<OperationResult> UpdateSupplierBalanceAsync(TbJournalEntryLine line);
        Task<OperationResult> AdjustSupplierBalanceAsync(AdjustSupplierBalanceDto adjustmentDto);
        Task<SupplierBalanceDto> GetSupplierBalanceAsync(Guid supplierId);
    }
}
