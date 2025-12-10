using BL.Contracts.Services.Base;
using Domains.Entities.Supplier;
using Shared.DTOs.Product;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierService : IBaseService<TbSupplier, SupplierDto>
    {
        Task<OperationResult> SaveAsync(SupplierFormDto dto);
        Task<SupplierFormDto> FindWithDetailsAsync(Guid id);
        //Task<OperationResult> UpdateAsync(SupplierFormDto dto);
    }
}
