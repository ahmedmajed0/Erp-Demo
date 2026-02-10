using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Accounting.JournalEntry;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Accounting.JournalEntry
{
    public interface IJournalEntryService : IBaseService<TbJournalEntry, JournalEntryDto>
    {
        Task<OperationResult> JournalEntryHandlerAsync(JournalEntryDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<JournalEntryDto> FindWithDetailsAsync(Guid id);
        Task<string> GenerateNextReferenceCodeAsync();
    }
}
