using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.SearchDto
{
    public class JournalEntrySearchDto : BaseSearchCriteriaModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ReferenceCode { get; set; }
    }
}
