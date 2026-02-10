using Shared.DTOs.CustomerPaymentVoucher;

namespace BL.Contracts.Services.CustomerPaymentVoucher
{
    public interface IVwCustomerPaymentDetailService
    {
        Task<IEnumerable<VwCustomerPaymentDetailDto>> GetByVoucherIdAsync(Guid voucherId);
        Task<IEnumerable<VwCustomerPaymentDetailDto>> GetBySalesInvoiceIdAsync(Guid salesInvoiceId);
    }
}
