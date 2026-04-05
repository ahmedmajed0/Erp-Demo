using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Purchase.Supplier;
using Shared.DTOs.Purchase.SupplierPayments;

namespace Ui.Areas.Dashboard.ViewModels.Purchase.SupplierPayment
{
    public class SupplierPaymentFormViewModel
    {
        public SupplierPaymentDto SupplierPayment { get; set; } = new();
        public IEnumerable<SupplierDto> Suppliers { get; set; } = new List<SupplierDto>();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();
    }
}
