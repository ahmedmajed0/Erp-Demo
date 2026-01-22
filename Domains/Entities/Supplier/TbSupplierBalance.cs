using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Customer;
using Domains.Entities.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Supplier
{
    public class TbSupplierBalance : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid SupplierId { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime LastTransactionDate { get; set; }

        public virtual TbOrganization? Organization { get; set; }
        public virtual TbSupplier? Supplier { get; set; }
    }
}
