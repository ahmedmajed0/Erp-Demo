using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Organization;
using Domains.Entities.Sales.SalesReturn;
using Domains.Views.Accounting.ChartOfAccount;
using Domains.Views.Accounting.JournalEntry;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Organization;
using Shared.DTOs.Sales.SalesReturn;

namespace BL.Mapper
{

    public partial class MappingProfile
    {
        private void ConfigureAccountingMappings()
        {

            CreateMap<TbChartOfAccount, ChartOfAccountDto>().ReverseMap();
            CreateMap<VwChartOfAccount, VwChartOfAccountDto>().ReverseMap();

            // Journal Entry
            CreateMap<TbJournalEntry, JournalEntryDto>()
                .ForMember(dest => dest.EntryDate, opt => opt.MapFrom(src => src.EntryDateUtc))
                .ReverseMap()
                .ForMember(dest => dest.EntryDateUtc, opt => opt.MapFrom(src => src.EntryDate));



            CreateMap<TbJournalEntryLine, JournalEntryLineDto>().ReverseMap();
            CreateMap<VwJournalEntry, VwJournalEntryDto>().ReverseMap();
            CreateMap<TbOrganizationAccountingSetting, OrganizationAccountingSettingDto>().ReverseMap();
        }
    }
}
