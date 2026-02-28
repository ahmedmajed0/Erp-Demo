using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities
{
    public class TbCountry : BaseEntity
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string Code { get; set; } = null!;             // EG (ISO 3166-1 alpha-2)
        public string PhoneCode { get; set; } = null!;        // +20
        public string Flag { get; set; } = null!;             // 🇪🇬 (emoji) or /flags/eg.svg
        public string TimeZoneId { get; set; } = null!;       // Egypt Standard Time
        public string CurrencyCode { get; set; } = null!;     // EGP
        public string CurrencySymbol { get; set; } = null!;   // ج.م
        public string DateFormat { get; set; } = "dd/MM/yyyy"; // تنسيق التاريخ
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 0;             // للترتيب في الـ Dropdown

        public virtual ICollection<TbBranch> Branches { get; set; } = new HashSet<TbBranch>();
        public virtual ICollection<TbOrganization> Organizations { get; set; } = new HashSet<TbOrganization>();
    }
}
