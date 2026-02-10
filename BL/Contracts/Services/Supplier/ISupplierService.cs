using BL.Contracts.Services.Base;
using Domains.Entities.Supplier;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierService : IBaseService<TbSupplier, SupplierDto>
    {
        Task<OperationResult> SaveAsync(SupplierFormDto dto);
        Task<SupplierFormDto> FindWithDetailsAsync(Guid id);
        //Task<OperationResult> UpdateAsync(SupplierFormDto dto);
    }
}
