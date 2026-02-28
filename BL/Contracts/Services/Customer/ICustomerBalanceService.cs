using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Customer;
using Shared.DTOs.Customer;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Customer
{
    public interface ICustomerBalanceService : IBaseService<TbCustomerBalance, CustomerBalanceDto>
    {
        Task<OperationResult> CreateInitialBalanceRecordAsync(Guid customerId, decimal openingBalance = 0);
        Task<OperationResult> UpdateCustomerBalance(TbJournalEntryLine line);
        Task<CustomerBalanceDto> GetCustomerBalanceAsync(Guid customerId);
    }
}
