using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class RefundFromSupplierDto
    {
        [Required]
        public Guid PurchaseReturnId { get; set; }

        [Required]
        public Guid AccountId { get; set; }  // الحساب اللي هنستلم فيه الفلوس

        [Required]
        [Range(0.01, 99999999999)]
        public decimal TotalAmount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string? Description { get; set; }

    }
}
