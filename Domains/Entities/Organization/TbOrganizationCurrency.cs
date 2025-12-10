using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Currency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Organization
{
    public class TbOrganizationCurrency : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public bool IsPrimary { get; set; }

        // Relations
        public virtual TbOrganization? Organization { get; set; }
        public virtual TbCurrency? Currency { get; set; }
    }
}
