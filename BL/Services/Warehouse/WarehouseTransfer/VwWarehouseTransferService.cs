using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Warehouse.WarehouseTransfer;
using BL.Extensions;
using BL.GeneralService.DateTimeSettings;
using DAL.Contracts.Repositories;
using DAL.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using Domains.Views.Product;
using Domains.Views.Warehouse.WarehouseTransfer;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.DTOs.Warehouse.WarehouseTransfer.SearchDto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Warehouse.WarehouseTransfer
{
    public class VwWarehouseTransferService : IVwWarehouseTransferService
    {
        private readonly IRepository<VwWarehouseTransfer> _baseRepository;
        private readonly IDateTimeService _dateTimeService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwWarehouseTransferService(
            IRepository<VwWarehouseTransfer> baseRepository,
            IDateTimeService dateTimeService,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _dateTimeService = dateTimeService;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PaginatedDataModel<VwWarehouseTransferDto>> GetPageAsync(TransferSearchDto searchModel, Guid organizationId)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwWarehouseTransfer, bool>> filter = x => x.OrganizationId == organizationId && x.IsDeleted == false;

            // Search specifically in ProductName field
            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                var transferNumberTerm = searchModel.SearchTerm.Trim().ToLower();
                filter = filter.And(x => x.TransferNumber != null && x.TransferNumber.ToLower().Contains(transferNumberTerm));
            }


            // Other filters
            if (searchModel.SourceId.HasValue)
            {
                filter = filter.And(x => x.SourceId == searchModel.SourceId.Value);
            }

            if (searchModel.DestinationId.HasValue)
            {
                filter = filter.And(x => x.DestinationId == searchModel.DestinationId.Value);
            }

            if (searchModel.Status != default)
            {
                filter = filter.And(x => x.Status == searchModel.Status);
            }


            if (searchModel.StartDate.HasValue)
            {
                // Treat the date as already UTC (ignore local timezone)
                var startDateUtc = new DateTime(
                    searchModel.StartDate.Value.Year,
                    searchModel.StartDate.Value.Month,
                    searchModel.StartDate.Value.Day,
                    0, 0, 0, DateTimeKind.Utc);

                filter = filter.And(x => x.TransferDateUTC >= startDateUtc);
            }

            if (searchModel.EndDate.HasValue)
            {
                // End of day in UTC
                var endDateUtc = new DateTime(
                    searchModel.EndDate.Value.Year,
                    searchModel.EndDate.Value.Month,
                    searchModel.EndDate.Value.Day,
                    23, 59, 59, 999, DateTimeKind.Utc).AddTicks(9999);

                filter = filter.And(x => x.TransferDateUTC < endDateUtc);
            }

            var transfers = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var transfersDtos = _mapper.MapList<VwWarehouseTransfer, VwWarehouseTransferDto>(transfers.Items);


            // Get TimeZone For The system 
            var userTimezone = await _dateTimeService.GetTimeZoneInfoAsync(); 
            foreach (var dto in transfersDtos)
                dto.UserTimeZone = userTimezone; // Set once per DTO

            return new PaginatedDataModel<VwWarehouseTransferDto>(
                transfersDtos,
                transfers.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }


        public async Task<IEnumerable<VwWarehouseTransferDto>> GetAllAsync(Guid OrganizationId)
        {
            try
            {
                if (OrganizationId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(OrganizationId));

                var entities = await _baseRepository.GetAsync(a => a.OrganizationId == OrganizationId && a.IsDeleted == false);
                var dtos = _mapper.MapList<VwWarehouseTransfer, VwWarehouseTransferDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.Transfer);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Transfer), ex);
            }
        }


    }
}
