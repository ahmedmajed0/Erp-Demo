using Shared.DTOs.Accounting.ChartOfAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.JournalEntry
{
    public class JournalEntryFromDto
    {
        public JournalEntryDto JournalEntry { get; set; } = new();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();
    }
}
