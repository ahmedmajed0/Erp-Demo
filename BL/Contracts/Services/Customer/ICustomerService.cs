using BL.Contracts.Services.Base;
using Domains.Entities.Customer;
using Shared.DTOs.Customer;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Customer
{
    public interface ICustomerService : IBaseService<TbCustomer, CustomerDto>
    {
        Task<OperationResult> SaveAsync(CustomerFormDto dto);
        Task<CustomerFormDto> FindWithDetailsAsync(Guid id);
        //Task<OperationResult> UpdateAsync(SupplierFormDto dto);
    }
}
