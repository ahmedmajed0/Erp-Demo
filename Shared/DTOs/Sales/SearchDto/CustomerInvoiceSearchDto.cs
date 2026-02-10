using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SearchDto
{
    public class CustomerInvoiceSearchDto : BaseSearchCriteriaModel
    {
        public Guid CustomerId { get; set; }  // Required - مش nullable
        public DocumentStatus? Status { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
    }
}
