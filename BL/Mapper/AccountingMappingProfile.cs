using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Package;
using Domains.Views.Accounting.ChartOfAccount;
using Domains.Views.Accounting.JournalEntry;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Package;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{

    public partial class MappingProfile
    {
        private void ConfigureAccountingMappings()
        {

            CreateMap<TbChartOfAccount, ChartOfAccountDto>().ReverseMap();
            CreateMap<VwChartOfAccount, VwChartOfAccountDto>().ReverseMap();

            // Journal Entry
            CreateMap<TbJournalEntry, JournalEntryDto>().ReverseMap();
            CreateMap<TbJournalEntryLine, JournalEntryLineDto>().ReverseMap();
            CreateMap<VwJournalEntry, VwJournalEntryDto>().ReverseMap();
        }
    }
}
