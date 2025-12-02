using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory.InventoryCount;
using BL.Extensions;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Views.Inventory;
using Domains.Views.Inventory.InventoryCount;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Inventory.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory.InventoryCount
{
    public class VwInventoryCountService : IVwInventoryCountService
    {
        private readonly IRepository<VwInventoryCount> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IDateTimeService _dateTimeService;

        public VwInventoryCountService(
            IRepository<VwInventoryCount> baseRepository,
            IBaseMapper mapper,
            ILogger logger,
            IDateTimeService dateTimeService)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
            _dateTimeService = dateTimeService;
        }

        public async Task<PaginatedDataModel<VwInventoryCountDto>> GetPageAsync(InventoryCountSearchDto searchModel, Guid organizationId)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwInventoryCount, bool>> filter = x => x.OrganizationId == organizationId && x.IsDeleted == false;

            // Search specifically in ProductName field




            // Other filters

            if (searchModel.WarehouseId.HasValue)
            {
                filter = filter.And(x => x.WarehouseId == searchModel.WarehouseId.Value);
            }

            if (searchModel.GainAccountId.HasValue)
            {
                filter = filter.And(x => x.GainAccountId == searchModel.GainAccountId.Value);
            }

            if (searchModel.LossAccountId.HasValue)
            {
                filter = filter.And(x => x.LossAccountId == searchModel.LossAccountId.Value);
            }

            if (searchModel.Status != null)
            {
                filter = filter.And(x => x.Status == searchModel.Status);
            }
            if (searchModel.StartDate.HasValue)
            {
                var dateFromLocal = searchModel.StartDate.Value.Date; // start of day
                var dateFromUTC = dateFromLocal.ToUniversalTime();
                filter = filter.And(x => x.CountDateUtc >= dateFromUTC);
            }
            if (searchModel.EndDate.HasValue)
            {
                var dateToLocal = searchModel.EndDate.Value.Date.AddDays(1).AddTicks(-1); // end of day
                var dateToUTC = dateToLocal.ToUniversalTime();
                filter = filter.And(x => x.CountDateUtc <= dateToUTC);
            }


            var transactions = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CountDateUtc));

            var dtos = _mapper.MapList<VwInventoryCount, VwInventoryCountDto>(transactions.Items);

            // Get TimeZone For The system 
            var userTimezone = await _dateTimeService.GetTimeZoneInfoAsync();
            foreach (var dto in dtos)
                dto.UserTimeZone = userTimezone; // Set once per DTO

            return new PaginatedDataModel<VwInventoryCountDto>(
                dtos,
                transactions.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }


        public async Task<VwInventoryCountDto> FindByIdAsync(Guid id)
        {
            try
            {
                var entity = await _baseRepository.FindAsync(a => a.InventoryCountId == id);

                var dto = _mapper.MapModel<VwInventoryCount, VwInventoryCountDto>(entity);

                // Get TimeZone For The system 
                var userTimezone = await _dateTimeService.GetTimeZoneInfoAsync();
                dto.UserTimeZone = userTimezone; // Set once per DTO

                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error("Error while getting VwInventoryCount");
                throw;
            }
        }
    }
}
