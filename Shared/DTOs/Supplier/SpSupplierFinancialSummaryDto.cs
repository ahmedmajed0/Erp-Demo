using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Supplier
{
    /// <summary>
    /// Financial summary for a supplier from SpSupplierFinancialSummaryDto
    /// </summary>
    public class SpSupplierFinancialSummaryDto
    {
        /// <summary>
        /// Total amount of all approved purchase invoices
        /// </summary>
        public decimal TotalInvoicesAmount { get; set; }

        /// <summary>
        /// Count of approved purchase invoices
        /// </summary>
        public int InvoicesCount { get; set; }

        /// <summary>
        /// Total remaining amount to pay across all invoices
        /// </summary>
        public decimal TotalOutstandingAmount { get; set; }

        /// <summary>
        /// Total overdue amount (invoices past due date with remaining balance)
        /// </summary>
        public decimal TotalOverdueAmount { get; set; }
    }
}
