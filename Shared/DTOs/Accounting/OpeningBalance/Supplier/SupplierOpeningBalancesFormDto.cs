using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Purchase.Supplier;

namespace Shared.DTOs.Accounting.OpeningBalance.Supplier
{
    public class SupplierOpeningBalancesFormDto
    {
        public IEnumerable<SupplierDto> Suppliers { get; set; } = new List<SupplierDto>();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();

        public SupplierOpeningBalancesRequestDto OpeningBalancesRequest { get; set; } = new SupplierOpeningBalancesRequestDto();
    }
}
