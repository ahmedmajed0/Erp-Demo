using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Tax
{
    public enum TaxType
    {
        Standard = 1,      // Regular VAT
        Reduced = 2,       // Reduced rate
        Zero = 3,          // 0% but taxable
        Exempt = 4         // Not taxable
    }
}
