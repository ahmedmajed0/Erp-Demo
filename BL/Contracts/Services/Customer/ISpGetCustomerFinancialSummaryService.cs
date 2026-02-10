using Shared.DTOs.Customer;

namespace BL.Contracts.Services.Customer
{
    public interface ISpGetCustomerFinancialSummaryService
    {
        Task<SpGetCustomerFinancialSummaryDto> FindByCustomerIdAsync(Guid customerId);
    }
}
