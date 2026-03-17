using BL.Contracts.Services.Base;
using Domains.Entities.Supplier;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.Procedures;
using Shared.DTOs.Supplier.Search;
using Shared.DTOs.Supplier.Views;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierService : IBaseService<TbSupplier, SupplierDto>
    {
        #region CRUD Functions
        new Task<SupplierDto> FindByIdAsync(Guid id);
        new Task<OperationResult> SaveAsync(SupplierDto dto);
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
