using Shared.DTOs.Purchase.SupplierPayments;

namespace BL.Contracts.Services.Purchase.SupplierPayment
{
    public interface IVwSupplierPaymentDetailService
    {
        Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByPaymentIdAsync(Guid voucherId);
        Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByPurchaseInvoiceIdAsync(Guid purchaseInvoiceId);
    }
}
