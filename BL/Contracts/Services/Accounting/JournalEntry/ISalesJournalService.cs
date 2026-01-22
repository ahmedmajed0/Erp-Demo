using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Accounting.JournalEntry
{
    public interface ISalesJournalService
    {
        Task<OperationResult> CreateSalesInvoiceEntryAsync(Guid salesInvoiceId);
        Task<OperationResult> CreateSalesReturnEntryAsync(Guid salesReturnId);
        Task<OperationResult> CreateCustomerReceiptEntryAsync(Guid paymentVoucherId);
        Task<OperationResult> CreateRefundToCustomerEntryAsync(Guid paymentVoucherId);
    }
}
