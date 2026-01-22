using Common.Enumerations.CustomerPaymentVoucher;
using Common.Enumerations.Payment;
using Domains.Contracts;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Customer;
using Domains.Entities.Organization;
using Domains.Entities.Supplier;
using Domains.Entities.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.CustomerPaymentVoucher
{
    public class TbCustomerPaymentVoucher : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid AccountId { get; set; }
        public string ReferenceCode { get; set; } = null!; // SPV-0001
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public CustomerVoucherType Type { get; set; }
        public bool PayOldFirst { get; set; } = false;
        public string? Description { get; set; }

        //Relations
        public virtual TbCustomer? Customer { get; set; }
        public virtual TbChartOfAccount? Account { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbCustomerPaymentVoucherItem> CustomerPaymentVoucherItems { get; set; } = new HashSet<TbCustomerPaymentVoucherItem>();
    }
}
