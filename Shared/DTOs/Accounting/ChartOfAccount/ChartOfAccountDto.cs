using Common.Enumerations.Accounting;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Resources.Enumerations;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount
{
    public class ChartOfAccountDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
        [ValidateNever]
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? Description { get; set; }
        public string Name
        => ResourceManager.CurrentLanguage == Language.Arabic ? NameAr : NameEn;

        public AccountType? AccountType { get; set; }
        [ValidateNever]
        public AccountCategory AccountCategory { get; set; } // Assets / Liabilities / Equity / Revenue / Expenses
        [ValidateNever]
        public AccountNature AccountNature { get; set; }     // Debit / Credit
        public AccountStatus AccountStatus { get; set; }     // Active / Archived
        public bool IsPostingAccount { get; set; }
    }
}
