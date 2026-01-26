using Domains.Contracts;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Base;
using Domains.Entities.CommonEntities;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Supplier
{
    public class TbSupplier :  BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public string Name { get; set; } = null!;
        public string? Phone { get; set; } 
        public string? Email { get; set; } 
        public string? BusinessName { get; set; }
        public string? WebsiteURL { get; set; }
        public string? VATNumber { get; set; }
        public string ReferenceCode { get; set; } = null!; // SUP-0001

        // Relations
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbAddress> SupplierAddresses { get; set; } = new List<TbAddress>();
        public virtual ICollection<TbContactInfo> SupplierContactInfos { get; set; } = new List<TbContactInfo>();
        public virtual ICollection<TbBankAccount> SupplierBankAccounts { get; set; } = new List<TbBankAccount>();
        public virtual ICollection<TbPurchaseInvoice> PurchaseInvoices { get; set; } = new HashSet<TbPurchaseInvoice>();
        public virtual ICollection<TbPurchaseOrder> PurchaseOrders { get; set; } = new HashSet<TbPurchaseOrder>();
        public virtual ICollection<TbPurchaseReturn> PurchaseReturns { get; set; } = new HashSet<TbPurchaseReturn>();
        public virtual ICollection<TbSupplierPaymentVoucher> SupplierPaymentVouchers { get; set; } = new HashSet<TbSupplierPaymentVoucher>();
        public virtual ICollection<TbSupplierBalance> SupplierBalances { get; set; } = new HashSet<TbSupplierBalance>();
        public virtual ICollection<TbJournalEntryLine> SupplierJournalEntryLines { get; set; } = new HashSet<TbJournalEntryLine>();
    }
}
