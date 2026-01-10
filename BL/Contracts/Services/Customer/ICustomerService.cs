using BL.Contracts.Services.Base;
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

namespace BL.Contracts.Services.Customer
{
    public interface ICustomerService : IBaseService<TbCustomer, CustomerDto>
    {
        Task<OperationResult> SaveAsync(CustomerFormDto dto);
        Task<CustomerFormDto> FindWithDetailsAsync(Guid id);
        //Task<OperationResult> UpdateAsync(SupplierFormDto dto);
    }
}
