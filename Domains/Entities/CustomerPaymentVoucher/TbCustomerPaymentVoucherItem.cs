using Domains.Entities.Base;
using Domains.Entities.Sales.SalesInvoice;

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
