using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.CustomerPaymentVoucher
{
    public class CustomerPaymentVoucherItemDto :BaseDto
    {
        public Guid VoucherId { get; set; }
        public Guid SalesInvoiceId { get; set; }
        public decimal PaidAmount { get; set; }
    }
}
