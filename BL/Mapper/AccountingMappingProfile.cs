using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Views.Accounting.ChartOfAccount;
using Domains.Views.Accounting.JournalEntry;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Accounting.JournalEntry;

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
