using Domains.Contracts;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;

namespace Domains.Entities.Organization
{
    public class TbOrganizationAccountingSetting : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }  

        // ===== Core Accounts (FK to ChartOfAccounts) =====
        public Guid CashAccountId { get; set; }
        public Guid InventoryAccountId { get; set; }
        public Guid AccountsReceivableId { get; set; }
        public Guid AccountsPayableId { get; set; }
        public Guid COGSAccountId { get; set; }  // Cost of Goods Sold
        public Guid ExpensesAccountId { get; set; }
        public Guid SalesRevenueAccountId { get; set; }
        public Guid SalesReturnAccountId { get; set; }  // Sales Return Account
        public Guid OpeningBalanceAccountId { get; set; }

        public Guid InputVATAccountId { get; set; }  // Input VAT (Purchases)
        public Guid OutputVATAccountId { get; set; }  // Output VAT (Sales)

        // ===== Accounting Settings =====
        public bool AutoPostJournalEntries { get; set; } = true;    // Automatically post journal entries



        // Relations
        public virtual TbOrganization? Organization { get; set; } = null!;
        public virtual TbChartOfAccount? CashAccount { get; set; } = null!;
        public virtual TbChartOfAccount InventoryAccount { get; set; } = null!;
        public virtual TbChartOfAccount AccountsReceivable { get; set; } = null!;
        public virtual TbChartOfAccount AccountsPayable { get; set; } = null!;
        public virtual TbChartOfAccount COGSAccount { get; set; } = null!;
        public virtual TbChartOfAccount ExpensesAccount { get; set; } = null!;
        public virtual TbChartOfAccount? InputVATAccount { get; set; }
        public virtual TbChartOfAccount? OutputVATAccount { get; set; }
        public virtual TbChartOfAccount? SalesRevenueAccount { get; set; }
    }
}
