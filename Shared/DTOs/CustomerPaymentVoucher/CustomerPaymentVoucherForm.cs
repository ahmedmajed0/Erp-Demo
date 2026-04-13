using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Sales.Customer;

namespace Shared.DTOs.CustomerPaymentVoucher
{
    public class CustomerPaymentVoucherForm
    {
        public CustomerPaymentVoucherDto CustomerPaymentVoucher { get; set; } = new();
        public IEnumerable<CustomerDto> Customers { get; set; } = new List<CustomerDto>();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();
    }
}
