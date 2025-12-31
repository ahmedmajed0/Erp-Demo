using Domains.Views.SupplierPaymentVoucher;
using Shared.DTOs.Product;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.SupplierPaymentVoucher
{
    public interface IVwSupplierPaymentDetailService
    {
        Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByVoucherIdAsync(Guid voucherId);
        Task<IEnumerable<VwSupplierPaymentDetailDto>> GetByPurchaseInvoiceIdAsync(Guid purchaseInvoiceId);
    }
}
