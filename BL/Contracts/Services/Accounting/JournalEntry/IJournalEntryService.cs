using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Accounting.OpeningBalance.Account;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.Accounting.OpeningBalance.Product;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Accounting.JournalEntry
{
    public interface IJournalEntryService : IBaseService<TbJournalEntry, JournalEntryDto>
    {
        Task<OperationResult> JournalEntryHandlerAsync(JournalEntryDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<JournalEntryDto> FindWithDetailsAsync(Guid id);
        Task<string> GenerateNextReferenceCodeAsync();
    }
}
