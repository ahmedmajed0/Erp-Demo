using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Sales.Customer;
using Shared.DTOs.Sales.Customer.Balance;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.Customer
{
    public interface ICustomerBalanceService : IBaseService<TbCustomerBalance, CustomerBalanceDto>
    {
        Task<OperationResult> CreateInitialBalanceRecordAsync(Guid customerId, decimal openingBalance = 0);
        Task<OperationResult> UpdateCustomerBalanceAsync(TbJournalEntryLine line);
        Task<OperationResult> AdjustCustomerBalanceAsync(AdjustCustomerBalanceDto adjustmentDto);
        Task<CustomerBalanceDto> GetCustomerBalanceAsync(Guid customerId);
    }
}
