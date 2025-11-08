using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory
{
    public class LastInventoryTransactionDto
    {
        public string NextTransactionReferenceCode { get; set; } = null!; // PO/SO/Invoice numbers
        public decimal LastRunningBalance { get; set; }
        public int NextNumber { get; set; }

    }
}
