using Common.Enumerations.Purchase.PurchaseReturn;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class VwSalesReturnDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid OriginalInvoiceId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid WarehouseId { get; set; }
        public InvoiceReturnStatus Status { get; set; }
        public string StatusText => Status.GetLocalizedName();
        public DateTime ReturnDate { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string OriginalInvoiceRefCode { get; set; } = null!;
        public decimal OriginalInvoiceRemainingToPay { get; set; } //Orignal Invoice Remaining Amount to Pay
        public string? Reason { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal AvailableBalance { get; set; }
        public bool IsDeleted { get; set; }
        public string CustomerName { get; set; } = null!;
        public string? CustomerVATNumber { get; set; }
    }
}
