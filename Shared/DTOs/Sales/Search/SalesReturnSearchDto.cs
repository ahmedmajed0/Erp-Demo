using Common.Enumerations;
using Common.Enumerations.Purchase.PurchaseReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.Search
{
    public class SalesReturnSearchDto : SalesSearchDto
    {
        public DocumentStatus? Status { get; set; }
        public InvoiceReturnStatus? ReturnStatus { get; set; }
    }
}
