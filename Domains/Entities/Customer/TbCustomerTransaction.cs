using Common.Enumerations.Accounting;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Customer
{
    public class TbCustomerTransaction : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime TransactionDate { get; set; }
        public TransactionType TransactionType { get; set; }
        public TransactionSourceType SourceType { get; set; }
        public Guid? SourceId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal BalanceAfter { get; set; }
        public string? Description { get; set; }

        public virtual TbOrganization? Organization { get; set; }
        public virtual TbCustomer? Customer { get; set; }
    }
}
