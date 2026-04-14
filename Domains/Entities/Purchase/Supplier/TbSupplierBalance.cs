using Domains.Entities.Base;

namespace Domains.Entities.Purchase.Supplier
{
    public class TbSupplierBalance : BaseEntity
    {
        public Guid SupplierId { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal DebitTotal { get; set; }
        public decimal CreditTotal { get; set; }
        public decimal Balance { get; set; }

        public virtual TbSupplier? Supplier { get; set; }
    }
}
