using Common.Enumerations;
using Common.Enumerations.Payment;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.Search
{
    public class CustomerInvoiceSearchDto : BaseSearchCriteriaModel
    {
        public Guid CustomerId { get; set; }  // Required - مش nullable
        public DocumentStatus? Status { get; set; }
    }
}
