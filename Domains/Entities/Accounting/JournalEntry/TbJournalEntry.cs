using Common.Enumerations.Accounting;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Accounting.JournalEntry
{
    public class TbJournalEntry : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid ReferenceId { get; set; }
        public JournalReferenceType ReferenceType { get; set; }
        public DateTime EntryDateUtc { get; set; }
        public string Description { get; set; } = null!;
        public string ReferenceCode { get; set; } = null!;
        public bool IsPosted { get; set; } = false;

        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbJournalEntryLine> JournalEntryLines { get; set; } = new HashSet<TbJournalEntryLine>();
    }
}
