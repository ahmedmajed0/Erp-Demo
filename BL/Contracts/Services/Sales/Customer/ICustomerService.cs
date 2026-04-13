using BL.Contracts.Services.Base;
using Common.Enumerations;
using Domains.Entities.Sales.Customer;
using Shared.DTOs.Sales.Customer;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.Customer
{
    public interface ICustomerService : IBaseService<TbCustomer, CustomerDto>
    {
        new Task<CustomerDto> FindByIdAsync(Guid id);
        new Task<OperationResult> SaveAsync(CustomerDto dto);
        Task<OperationResult> ChangeActivationStatusAsync(Guid customerId, ActivationStatus status);
        new Task<IEnumerable<CustomerDto>> GetAllAsync();
    }
}
