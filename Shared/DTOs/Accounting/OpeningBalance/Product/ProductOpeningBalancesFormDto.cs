using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Product;
using Shared.DTOs.Warehouse;

namespace Shared.DTOs.Accounting.OpeningBalance.Product
{
    public class ProductOpeningBalancesFormDto
    {
        public IEnumerable<WarehouseDto> Warehouses { get; set; } = new List<WarehouseDto>();
        public IEnumerable<ProductDto> Products { get; set; } = new List<ProductDto>();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();

        public ProductOpeningBalancesRequestDto OpeningBalancesRequest { get; set; } = new ProductOpeningBalancesRequestDto();
    }
}
