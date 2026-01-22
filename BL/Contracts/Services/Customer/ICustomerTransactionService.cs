using BL.Contracts.Services.Base;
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
    public interface ICustomerTransactionService : IBaseService<TbCustomerTransaction, CustomerTransactionDto>
    {
        new Task<OperationResult> CreateAsync(CustomerTransactionDto dto);
        Task<OperationResult> AddOpeningBalanceAsync(Guid customerId, decimal amount);
        Task<OperationResult> RecordReturnTransactionAsync(Guid returnId);
        Task<OperationResult> RecordInvoiceTransactionAsync(Guid invoiceId);
        Task<OperationResult> RecordPaymentTransactionAsync(Guid paymentVoucherId);
        Task<OperationResult> RecordRefundTransactionAsync(Guid paymentVoucherId);
    }
}
