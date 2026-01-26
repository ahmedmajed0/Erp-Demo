using Domains.Contracts;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Base;
using Domains.Entities.CommonEntities;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Customer
{
    public class TbCustomer : BaseEntity , IOrganizationScoped
    {
        // ===== Multi-Tenant =====
        public Guid OrganizationId { get; set; }

        // ===== Basic Identity =====
        public string Name { get; set; } = null!;
        public string ReferenceCode { get; set; } = null!; // CUS-0001

        // ===== Contact Info =====
        public string? Phone { get; set; }
        public string? Email { get; set; }


        // ===== Business Info =====
        public bool IsBusinessCustomer { get; set; }   // B2B vs B2C
        public string? BusinessName { get; set; }
        public string? VATNumber { get; set; }
        public string? WebsiteUrl { get; set; }

        // Relations
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbAddress> CustomerAddresses { get; set; } = new List<TbAddress>();
        public virtual ICollection<TbContactInfo> CustomerContactInfos { get; set; } = new List<TbContactInfo>();
        public virtual ICollection<TbSalesInvoice> SalesInvoices { get; set; } = new List<TbSalesInvoice>();
        public virtual ICollection<TbSalesQuote> SalesQuotes { get; set; } = new List<TbSalesQuote>();
        public virtual ICollection<TbCustomerPaymentVoucher> CustomerPaymentVouchers { get; set; } = new List<TbCustomerPaymentVoucher>();
        public virtual ICollection<TbSalesReturn> SalesReturns { get; set; } = new HashSet<TbSalesReturn>();
        public virtual ICollection<TbCustomerBalance> CustomerBalances { get; set; } = new HashSet<TbCustomerBalance>();
        public virtual ICollection<TbJournalEntryLine> CustomerJournalEntryLines { get; set; } = new HashSet<TbJournalEntryLine>();
    }
}
