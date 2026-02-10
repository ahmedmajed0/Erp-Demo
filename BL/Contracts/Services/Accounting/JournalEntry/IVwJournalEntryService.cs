using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Accounting.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Accounting.JournalEntry
{
    public interface IVwJournalEntryService
    {
        Task<PaginatedDataModel<VwJournalEntryDto>> GetPageAsync(JournalEntrySearchDto criteriaModel);
    }
}
