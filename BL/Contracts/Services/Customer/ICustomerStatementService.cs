using Shared.DTOs.Customer;

namespace BL.Contracts.Services.Customer
{
    public interface ICustomerStatementService
    {
        Task<CustomerStatementDto> GetCustomerStatementAsync(Guid customerId);
    }
}
