using Shared.GeneralModels.ResultModels;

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
