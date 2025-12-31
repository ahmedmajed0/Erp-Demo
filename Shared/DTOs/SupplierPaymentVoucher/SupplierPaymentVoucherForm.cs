using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.SupplierPaymentVoucher
{
    public class SupplierPaymentVoucherForm
    {
        public SupplierPaymentVoucherDto SupplierPaymentVoucher { get; set; } = new();
        public IEnumerable<SupplierDto> Suppliers { get; set; } = new List<SupplierDto>();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();
    }
}
