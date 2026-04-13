using Common.Enumerations;
using Common.Enumerations.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.Search
{
    public class SalesInvoiceSearchDto : SalesSearchDto
    {
        public DocumentStatus? Status { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
    }
}
