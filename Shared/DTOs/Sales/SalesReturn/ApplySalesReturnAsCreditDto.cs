using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class ApplySalesReturnAsCreditDto
    {
        [Required]
        public Guid SalesReturnId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal CreditAmount { get; set; }
    }
}
