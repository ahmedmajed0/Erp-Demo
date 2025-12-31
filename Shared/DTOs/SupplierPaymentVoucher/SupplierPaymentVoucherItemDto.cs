using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.SupplierPaymentVoucher
{
    public class SupplierPaymentVoucherItemDto : BaseDto
    {
        public Guid VoucherId { get; set; }
        public Guid PurchaseInvoiceId { get; set; }
        public decimal PaidAmount { get; set; }
    }
}
