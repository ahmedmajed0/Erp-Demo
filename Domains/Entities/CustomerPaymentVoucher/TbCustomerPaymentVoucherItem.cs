using Domains.Entities.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.CustomerPaymentVoucher
{
    public class TbCustomerPaymentVoucherItem : BaseEntity
    {
        public Guid VoucherId { get; set; }
        public Guid SalesInvoiceId { get; set; }
        public decimal PaidAmount { get; set; }

        //Relations
        public virtual TbSalesInvoice? SalesInvoice { get; set; }
        public virtual TbCustomerPaymentVoucher? CustomerPaymentVoucher { get; set; }
    }
}
