using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Accounting.JournalEntry
{
    public class VwJournalEntry : IOrganizationScoped
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public DateTime EntryDate { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsPosted { get; set; }
        public bool IsDeleted { get; set; }

        public int LinesCount { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
    }
}
