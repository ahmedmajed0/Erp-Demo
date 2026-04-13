using Domains.Contracts;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Sales.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Accounting.JournalEntry
{
    public class TbJournalEntryLine : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid JournalEntryId { get; set; }
        public Guid AccountId { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? SupplierId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? Notes { get; set; }

        public virtual TbOrganization? Organization { get; set; }
        public virtual TbJournalEntry? JournalEntry { get; set; } 
        public virtual TbChartOfAccount? Account { get; set; } 
        public virtual TbCustomer? Customer { get; set; } 
        public virtual TbSupplier? Supplier { get; set; } 
    }
}
