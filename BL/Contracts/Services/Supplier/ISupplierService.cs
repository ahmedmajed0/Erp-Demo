using BL.Contracts.Services.Base;
using Domains.Entities.Supplier;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierService : IBaseService<TbSupplier, SupplierDto>
    {
        new Task<SupplierDto> FindByIdAsync(Guid id);
        new Task<OperationResult> SaveAsync(SupplierDto dto);
    }
}
