using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.CustomerPaymentVoucher
{
    public class CustomerPaymentVoucherForm
    {
        public CustomerPaymentVoucherDto CustomerPaymentVoucher { get; set; } = new();
        public IEnumerable<CustomerDto> Customers { get; set; } = new List<CustomerDto>();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();
    }
}
