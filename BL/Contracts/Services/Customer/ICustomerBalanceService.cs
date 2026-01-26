using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Customer;
using Shared.DTOs.Customer;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Customer
{
    public interface ICustomerBalanceService : IBaseService<TbCustomerBalance, CustomerBalanceDto>
    {
        Task<OperationResult> UpdateCustomerBalance(TbJournalEntryLine line);
        Task<CustomerBalanceDto> GetCustomerBalanceAsync(Guid customerId);
    }
}
