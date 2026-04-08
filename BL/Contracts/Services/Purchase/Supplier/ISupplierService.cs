using BL.Contracts.Services.Base;
using Common.Enumerations;
using Domains.Entities.Purchase.Supplier;
using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.Supplier;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.Supplier
{
    public interface ISupplierService : IBaseService<TbSupplier, SupplierDto>
    {
        #region CRUD Functions
        new Task<SupplierDto> FindByIdAsync(Guid id);
        new Task<OperationResult> SaveAsync(SupplierDto dto);
        Task<OperationResult> ChangeActivationStatusAsync(Guid supplierId, ActivationStatus status);
        new Task<IEnumerable<SupplierDto>> GetAllAsync();

        #endregion


        #region Views Functions
        Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto searchModel);
        Task<VwSupplierWithBalanceDto> GetSupplierWithBalanceByIdAsync(Guid supplierId);
        #endregion

        #region Procedures Functions
        Task<SpSupplierFinancialSummaryDto> GetFinancialSummaryAsync(Guid supplierId);
        #endregion
    }
}
