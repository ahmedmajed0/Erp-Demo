using Common.Enumerations.Accounting;
using Shared.DTOs.Accounting.ChartOfAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Organization
{
    public class OrganizationAccountingSettingFormDto
    {
        public OrganizationAccountingSettingFormDto()
        {
            Setting = new OrganizationAccountingSettingDto();
            Accounts = new List<ChartOfAccountDto>();
        }
        public OrganizationAccountingSettingDto Setting { get; set; }
        public List<ChartOfAccountDto> Accounts { get; set; }


        // Filtered lists
        public IEnumerable<ChartOfAccountDto> IncomeAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.Income || x.AccountType == AccountType.OtherIncome);
        public IEnumerable<ChartOfAccountDto> SalesReturnAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.SalesReturn);
        public IEnumerable<ChartOfAccountDto> ReceivableAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.Receivable);
        public IEnumerable<ChartOfAccountDto> PayableAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.Payable);
        public IEnumerable<ChartOfAccountDto> InventoryAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.CurrentAssets);
        public IEnumerable<ChartOfAccountDto> COGSAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.CostOfRevenue);
        public IEnumerable<ChartOfAccountDto> InputVATAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.InputTax);
        public IEnumerable<ChartOfAccountDto> OutputVATAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.OutputTax);
        public IEnumerable<ChartOfAccountDto> CashAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.BankAndCash);
        public IEnumerable<ChartOfAccountDto> ExpenseAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.Expenses);
        public IEnumerable<ChartOfAccountDto> EquityAccounts =>
            Accounts.Where(x => x.AccountType == AccountType.Equity);
    }
}
