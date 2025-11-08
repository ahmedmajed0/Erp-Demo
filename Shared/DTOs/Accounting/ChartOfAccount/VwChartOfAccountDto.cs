using Common.Enumerations.Accounting;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount
{
    public class VwChartOfAccountDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        [JsonIgnore]
        public string Name
        => ResourceManager.CurrentLanguage == Language.Arabic ? NameAr : NameEn;
        public string? Description { get; set; }
        public AccountCategory AccountCategory { get; set; } // Assets / Liabilities / Equity / Revenue / Expenses
        public AccountNature AccountNature { get; set; }     // Debit / Credit
        public AccountStatus AccountStatus { get; set; }     // Active / Archived
        public string? ParentCode { get; set; } 
        public string? ParentNameAr { get; set; } 
        public string? ParentNameEn { get; set; } 

        [JsonIgnore]
        public string? ParenName
        => ResourceManager.CurrentLanguage == Language.Arabic ? ParentNameAr : ParentNameEn;
    }
}
