using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Accounting
{
    public enum AccountType
    {
        // Assets
        Receivable = 1,
        BankAndCash = 2,
        CurrentAssets = 3,
        NonCurrentAssets = 4,
        Prepayments = 5,
        FixedAssets = 6,

        // Liabilities
        Payable = 7,
        CreditCard = 8,
        CurrentLiabilities = 9,
        NonCurrentLiabilities = 10,

        // Equity
        Equity = 11,
        CurrentYearEarnings = 12,

        // Income
        Income = 13,
        OtherIncome = 14,
        SalesReturn = 15,

        // Expense
        Expenses = 16,
        Depreciation = 17,
        CostOfRevenue = 18,
        OtherExpense = 19,

        // Other
        OffBalanceSheet = 20,

        // Taxes
        OutputTax = 21,   // ضريبة المبيعات
        InputTax = 22    // ضريبة المشتريات


    }
}
