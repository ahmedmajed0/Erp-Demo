using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Inventory
{
    public enum InventoryTransactionType
    {
        Purchase = 1,    
        Sales = 2,        
        TransferOut = 3,
        TransferIn = 4,
        PurchaseReturn = 5 ,
        SaleReturn = 6 ,
        OpeneingBalance = 7,
        ManualAdding = 8,
        ManualRemoving = 9,
        InventoryCountAdjustment = 10,
        PurchaseInvoice = 11,
    }
}
