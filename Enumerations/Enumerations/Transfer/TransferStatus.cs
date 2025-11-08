using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Transfer
{
    public enum TransferStatus
    {
        InProgress = 1,      // Transfer created, items deducted from source
        Received = 2,    // Transfer received at destination
        Cancelled = 3     // Transfer cancelled (optional, for flexibility)
    }
}
