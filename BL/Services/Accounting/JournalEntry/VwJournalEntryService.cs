using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Accounting.JournalEntry;
using Domains.Views.Purchase.PurchaseInvoice;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Accounting.SearchDto;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Accounting.JournalEntry
{
    public class VwJournalEntryService : IVwJournalEntryService
    {
        private readonly IRepository<VwJournalEntry> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwJournalEntryService(
            IRepository<VwJournalEntry> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<VwJournalEntryDto>> GetPageAsync(JournalEntrySearchDto criteriaModel)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            var searchModel = criteriaModel as JournalEntrySearchDto;

            Expression<Func<VwJournalEntry, bool>> filter = x => x.IsDeleted == false;

            if (searchModel != null)
            {

                if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                {
                    var refTerm = searchModel.ReferenceCode.Trim().ToLower();
                    filter = filter.And(x => x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(refTerm));
                }

                if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
                {
                    var term = searchModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.Description != null && x.Description.ToLower().Contains(term)));
                }

                if (searchModel.StartDate.HasValue)
                {
                    var dateFromLocal = searchModel.StartDate.Value.Date;
                    filter = filter.And(x => x.EntryDate >= dateFromLocal);
                }

                if (searchModel.EndDate.HasValue)
                {
                    var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                    filter = filter.And(x => x.EntryDate <= dateToLocal);
                }
            }

            var result = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: q => q.OrderByDescending(x => x.EntryDate));

            var dtos = _mapper.MapList<VwJournalEntry, VwJournalEntryDto>(result.Items);

            return new PaginatedDataModel<VwJournalEntryDto>(
                dtos,
                result.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
    }
}
