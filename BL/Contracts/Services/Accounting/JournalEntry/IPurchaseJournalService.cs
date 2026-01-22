using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Accounting.JournalEntry
{
    public interface IPurchaseJournalService
    {
        Task<OperationResult> CreatePurchaseInvoiceEntryAsync(Guid purchaseInvoiceId);
        Task<OperationResult> CreatePurchaseReturnEntryAsync(Guid purchaseReturnId);
        Task<OperationResult> CreateSupplierPaymentEntryAsync(Guid paymentVoucherId);
        Task<OperationResult> CreateRefundFromSupplierEntryAsync(Guid paymentVoucherId);
    }
}
