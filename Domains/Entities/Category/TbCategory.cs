using Domains.Entities.Base;
using Domains.Entities.Product;

namespace Domains.Entities.Category
{
    public class TbCategory : BaseEntity 
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;

        // Relationships
        public virtual ICollection<TbProduct> Products { get; set; } = new HashSet<TbProduct>();
    }
}
