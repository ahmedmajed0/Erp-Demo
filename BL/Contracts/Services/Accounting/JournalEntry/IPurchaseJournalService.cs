using Shared.GeneralModels.ResultModels;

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
