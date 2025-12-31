using Domains.Entities.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Unit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.SupplierPaymentVoucher
{
    public class TbSupplierPaymentVoucherItem : BaseEntity
    {
        public Guid VoucherId { get; set; }
        public Guid PurchaseInvoiceId { get; set; } 
        public decimal PaidAmount { get; set; }

        //Relations
        public virtual TbPurchaseInvoice? PurchaseInvoice { get; set; }
        public virtual TbSupplierPaymentVoucher? SupplierPaymentVoucher { get; set; }
    }
}
