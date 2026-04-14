
using Shared.DTOs.Accounting.JournalEntry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ui.Areas.Dashboard.ViewModels.Accounting.JournalEntry
{
    public class JournalEntryFromViewModel
    {
        public JournalEntryDto JournalEntry { get; set; } = new();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();
    }
}
