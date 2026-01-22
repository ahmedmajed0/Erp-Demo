using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.JournalEntry
{
    public class JournalEntryDto : BaseDto
    {
        public DateTime EntryDate { get; set; }
        public string Description { get; set; } = null!;
        public string ReferenceCode { get; set; } = null!;
        public bool IsPosted { get; set; } = false;

        public List<JournalEntryLineDto> EntryLines { get; set; } = new List<JournalEntryLineDto>();
    }
}
