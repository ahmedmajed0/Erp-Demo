using DAL.Models;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Accounting.SearchDto;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Accounting.JournalEntry
{
    public interface IVwJournalEntryService
    {
        Task<PaginatedDataModel<VwJournalEntryDto>> GetPageAsync(JournalEntrySearchDto criteriaModel);
    }
}
