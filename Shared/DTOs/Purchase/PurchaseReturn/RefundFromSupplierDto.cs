using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class RefundFromSupplierDto : RefundBaseDto
    {
        [Required]
        public Guid PurchaseReturnId { get; set; }

    }
}
