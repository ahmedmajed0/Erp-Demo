using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.PaymentTerm
{
    public class TbPaymentTerm : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public int DueAfterDays { get; set; }
        public string? Description { get; set; }
        public bool IsDefault { get; set; }

        //Relations
        public virtual ICollection<TbPurchaseInvoice> PurchaseInvoices { get; set; } = new HashSet<TbPurchaseInvoice>();
    }
}
