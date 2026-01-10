using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.CustomerPaymentVoucher
{
    public interface IVwCustomerPaymentDetailService
    {
        Task<IEnumerable<VwCustomerPaymentDetailDto>> GetByVoucherIdAsync(Guid voucherId);
        Task<IEnumerable<VwCustomerPaymentDetailDto>> GetBySalesInvoiceIdAsync(Guid salesInvoiceId);
    }
}
