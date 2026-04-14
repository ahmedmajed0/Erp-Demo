using Common.Enumerations.Accounting;
using Domains.Entities.Base;

namespace Domains.Entities.Accounting.JournalEntry
{
    public class TbJournalEntry : BaseEntity
    {
        public Guid ReferenceId { get; set; }
        public JournalReferenceType ReferenceType { get; set; }
        public DateTime EntryDateUtc { get; set; }
        public string Description { get; set; } = null!;
        public string ReferenceCode { get; set; } = null!;
        public bool IsPosted { get; set; } = false;

        public virtual ICollection<TbJournalEntryLine> JournalEntryLines { get; set; } = new HashSet<TbJournalEntryLine>();
    }
}
