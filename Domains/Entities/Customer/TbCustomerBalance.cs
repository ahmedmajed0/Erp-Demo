using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Customer
{
    public class TbCustomerBalance : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal DebitTotal { get; set; }
        public decimal CreditTotal { get; set; }
        public decimal Balance { get; set; }  // debit - credit

        public virtual TbOrganization? Organization { get; set; }
        public virtual TbCustomer? Customer { get; set; }
    }
}
