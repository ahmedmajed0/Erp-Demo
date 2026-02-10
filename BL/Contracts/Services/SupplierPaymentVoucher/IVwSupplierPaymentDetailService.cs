using Shared.DTOs.SupplierPaymentVoucher;

namespace BL.Contracts.Services.SupplierPaymentVoucher
{
    public interface IVwSupplierPaymentDetailService
    {
        Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByVoucherIdAsync(Guid voucherId);
        Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByPurchaseInvoiceIdAsync(Guid purchaseInvoiceId);
    }
}
