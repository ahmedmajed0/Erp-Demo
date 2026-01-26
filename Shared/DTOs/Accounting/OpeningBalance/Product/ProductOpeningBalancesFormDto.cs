using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Product;
using Shared.DTOs.Supplier;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
