using Shared.DTOs.Accounting.ChartOfAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse
{
    public class WarehouseFormDto
    {
        public WarehouseFormDto()
        {
            Warehouse = new WarehouseDto();
            AllAccounts = new List<ChartOfAccountDto>();
        }
        public WarehouseDto Warehouse { get; set; }
        public IEnumerable<ChartOfAccountDto> AllAccounts { get; set; }
    }
}
