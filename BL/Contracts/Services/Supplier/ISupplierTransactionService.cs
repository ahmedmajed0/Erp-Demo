using BL.Contracts.Services.Base;
using Domains.Entities.Supplier;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Supplier
{
    public interface ISupplierTransactionService : IBaseService<TbSupplierTransaction, SupplierTransactionDto>
    {
        new Task<OperationResult> CreateAsync(SupplierTransactionDto dto);
        Task<OperationResult> AddOpeningBalanceAsync(Guid supplierId, decimal amount);
        Task<OperationResult> RecordPurchaseInvoiceTransactionAsync(Guid invoiceId);
        Task<OperationResult> RecordPurchaseReturnTransactionAsync(Guid returnId);
        Task<OperationResult> RecordPaymentTransactionAsync(Guid paymentVoucherId);
        Task<OperationResult> RecordRefundTransactionAsync(Guid refundVoucherId);
    }
}
