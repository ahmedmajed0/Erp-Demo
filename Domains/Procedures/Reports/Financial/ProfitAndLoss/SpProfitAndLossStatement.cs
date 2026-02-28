using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Financial.ProfitAndLoss
{
    public class SpProfitAndLossStatement
    {
        public decimal Revenue { get; set; }
        public decimal SalesReturns { get; set; }
        public decimal NetRevenue { get; set; }
        public decimal CostOfRevenue { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal OperatingExpenses { get; set; }
        public decimal Depreciation { get; set; }
        public decimal TotalOperatingExpenses { get; set; }
        public decimal OperatingProfit { get; set; }
        public decimal OtherIncome { get; set; }
        public decimal OtherExpenses { get; set; }
        public decimal ProfitBeforeTax { get; set; }
        public decimal TaxExpense { get; set; }
        public decimal NetProfit { get; set; }
    }
}
