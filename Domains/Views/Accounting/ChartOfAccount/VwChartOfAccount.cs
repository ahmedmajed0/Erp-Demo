using Common.Enumerations.Accounting;
using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Accounting.ChartOfAccount
{
    public class VwChartOfAccount : IOrganizationScoped
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? Description { get; set; }
        public AccountCategory AccountCategory { get; set; } // Assets / Liabilities / Equity / Revenue / Expenses
        public AccountNature AccountNature { get; set; }     // Debit / Credit
        public AccountStatus AccountStatus { get; set; }     // Active / Archived
        public DateTime CreatedDateUtc { get; set; }
        public string? ParentCode { get; set; } 
        public string? ParentNameAr { get; set; } 
        public string? ParentNameEn { get; set; } 
    }
}
