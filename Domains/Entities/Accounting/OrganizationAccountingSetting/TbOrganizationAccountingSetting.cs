using Domains.Contracts;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Accounting.OrganizationAccSetting
{
    public class TbOrganizationAccountingSetting : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }  // FK to Organization

        // ===== الحسابات الأساسية (FK to ChartOfAccounts) =====
        public Guid CashAccountId { get; set; }
        public Guid? BankAccountId { get; set; }  // اختياري
        public Guid InventoryAccountId { get; set; }
        public Guid AccountsReceivableId { get; set; }
        public Guid AccountsPayableId { get; set; }
        public Guid COGSAccountId { get; set; }  // تكلفة البضاعة المباعة
        public Guid ExpensesAccountId { get; set; }
        public Guid SalesRevenueAccountId { get; set; }
        public Guid SalesReturnAccountId { get; set; }  // حساب مرتجع المبيعات
        public Guid OpeningBalanceAccountId { get; set; }

        public Guid? InputVATAccountId { get; set; }  // ض.ق.م على المشتريات
        public Guid? OutputVATAccountId { get; set; }  // ض.ق.م على المبيعات

        // ===== إعدادات تحكم =====
        public bool AutoPostJournalEntries { get; set; } = true;   // ترحيل القيود تلقائي


        // 🧠 إعدادات مالية
        public bool AllowNegativeCustomerBalance { get; set; } = false;
        public bool AllowNegativeSupplierBalance { get; set; } = false;



        // ===== علاقات افتراضية (Optional EF Core Navigation) =====
        public virtual TbOrganization? Organization { get; set; } = null!;
        public virtual TbChartOfAccount CashAccount { get; set; } = null!;
        public virtual TbChartOfAccount? BankAccount { get; set; }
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
