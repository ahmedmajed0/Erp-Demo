using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseReturn;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SearchDto
{
    public class SalesSearchDto : BaseSearchCriteriaModel
    {
        public Guid? CustomerId { get; set; }
        public Guid? WarehouseId { get; set; }
        public DocumentStatus? Status { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public InvoiceReturnStatus? ReturnStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ReferenceCode { get; set; }
    }
}
