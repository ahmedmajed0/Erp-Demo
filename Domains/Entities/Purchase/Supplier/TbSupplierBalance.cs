using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;

namespace Domains.Entities.Purchase.Supplier
{
    public class TbSupplierBalance : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid SupplierId { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal DebitTotal { get; set; }
        public decimal CreditTotal { get; set; }
        public decimal Balance { get; set; }

        public virtual TbOrganization? Organization { get; set; }
        public virtual TbSupplier? Supplier { get; set; }
    }
}
