using Common.Enumerations.CommonEntities;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.PaymentTerm;
using Domains.Entities.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Purchase.PurchaseInvoice
{
    public class TbPurchaseInvoice : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid PaymentTermId { get; set; }
        public Guid SupplierId { get; set; }
        public PurchaseType Type { get; set; } // Order or Invoice
        public PurchaseStatus Status { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? SupplyDate { get; set; }
        public string ReferenceCode { get; set; } = null!;  
        public Guid? ConvertedFromPOId { get; set; }      // Link to original PO
        public string? Description { get; set; }
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        //Relations
        public virtual TbSupplier? Supplier { get; set; }
        public virtual TbPaymentTerm? PaymentTerm { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbPurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new HashSet<TbPurchaseInvoiceItem>();
    }
}
