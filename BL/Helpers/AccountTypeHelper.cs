using Common.Enumerations.Accounting;
using Resources;
using Shared.DTOs.Accounting.ChartOfAccount.AccountTypeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Helpers
{
    public static class AccountTypeHelper
    {
        // الـ Dropdown Structure
        public static List<AccountTypeGroupDto> GetDropdownStructure() => new()
    {
        new()
        {
            Group = "Balance Sheet",
            Categories = new()
            {
                new()
                {
                    Label = "Assets",
                    Category = AccountCategory.Assets,
                    Types = new()
                    {
                        new(AccountType.Receivable, ErpResources.Receivable),
                        new(AccountType.BankAndCash, ErpResources.BankAndCash),
                        new(AccountType.CurrentAssets, ErpResources.CurrentAssets),
                        new(AccountType.NonCurrentAssets, ErpResources.NonCurrentAssets),
                        new(AccountType.Prepayments, ErpResources.Prepayments),
                        new(AccountType.FixedAssets, ErpResources.FixedAssets),
                    }
                },
                new()
                {
                    Label = "Liabilities",
                    Category = AccountCategory.Liabilities,
                    Types = new()
                    {
                        new(AccountType.Payable, ErpResources.Payable),
                        new(AccountType.CreditCard, ErpResources.CreditCard),
                        new(AccountType.CurrentLiabilities, ErpResources.CurrentLiabilities),
                        new(AccountType.NonCurrentLiabilities, ErpResources.NonCurrentLiabilities),
                    }
                },
                new()
                {
                    Label = "Equity",
                    Category = AccountCategory.Equity,
                    Types = new()
                    {
                        new(AccountType.Equity, ErpResources.Equity),
                        new(AccountType.CurrentYearEarnings, ErpResources.CurrentYearEarnings),
                    }
                },
            }
        },
        new()
        {
            Group = "Profit & Loss",
            Categories = new()
            {
                new()
                {
                    Label = "Income",
                    Category = AccountCategory.Income,
                    Types = new()
                    {
                        new(AccountType.Income, ErpResources.Income),
                        new(AccountType.OtherIncome, ErpResources.OtherIncome),
                    }
                },
                new()
                {
                    Label = "Expense",
                    Category = AccountCategory.Expense,
                    Types = new()
                    {
                        new(AccountType.Expenses, ErpResources.Expenses),
                        new(AccountType.Depreciation, ErpResources.Depreciation),
                        new(AccountType.CostOfRevenue, ErpResources.CostOfRevenue),
                    }
                },
            }
        },
        new()
        {
            Group = "Other",
            Categories = new()
            {
                new()
                {
                    Label = "Off-Balance Sheet",
                    Category = AccountCategory.OffBalanceSheet,
                    Types = new()
                    {
                        new(AccountType.OffBalanceSheet, ErpResources.OffBalanceSheet),
                    }
                }
            }
        }
    };

        // بيرجع الـ Category من الـ Type تلقائي
        public static AccountCategory GetCategory(AccountType type) => type switch
        {
            AccountType.InputTax or
            AccountType.Receivable or
            AccountType.BankAndCash or
            AccountType.CurrentAssets or
            AccountType.NonCurrentAssets or
            AccountType.Prepayments or
            AccountType.FixedAssets => AccountCategory.Assets,

            AccountType.Payable or
            AccountType.OutputTax or
            AccountType.CreditCard or
            AccountType.CurrentLiabilities or
            AccountType.NonCurrentLiabilities => AccountCategory.Liabilities,

            AccountType.Equity or
            AccountType.CurrentYearEarnings => AccountCategory.Equity,

            AccountType.Income or
            AccountType.SalesReturn or
            AccountType.OtherIncome => AccountCategory.Income,

            AccountType.Expenses or
            AccountType.Depreciation or
            AccountType.OtherExpense or
            AccountType.CostOfRevenue => AccountCategory.Expense,

            _ => AccountCategory.OffBalanceSheet
        };

        // بيرجع الـ Nature تلقائي
        public static AccountNature GetNature(AccountType type) => type switch
        {
            AccountType.Income or
            AccountType.OtherIncome or
            AccountType.Equity or
            AccountType.CurrentYearEarnings or
            AccountType.Payable or
            AccountType.CreditCard or
            AccountType.OutputTax or
            AccountType.CurrentLiabilities or
            AccountType.NonCurrentLiabilities => AccountNature.Credit,

            _ => AccountNature.Debit
        };
    }
}
