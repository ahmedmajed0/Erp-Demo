using Domains.Entities.Base;
using Domains.Entities.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Currency
{
    public class TbCurrency : BaseEntity
    {
        public string Code { get; set; } = null!;   // USD, SAR, EGP
        public string NameAr { get; set; } = null!; 
        public string NameEn { get; set; } = null!;  
        public string Symbol { get; set; } = null!; // $, ر.س, ج.م

        //Relations 
        public virtual ICollection<TbOrganizationCurrency> OrganizationCurrencies { get; set; } = new List<TbOrganizationCurrency>();
    }
}
