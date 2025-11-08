using BL.Contracts.IMapper;
using BL.Contracts.Services.Inventory;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Procedures.Inventory;
using Domains.Views.Inventory;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Inventory
{
    public class SpGetInventoryTransactionService : ISpGetInventoryTransactionService
    {
        private readonly IRepository<SpGetInventoryTransaction> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public SpGetInventoryTransactionService(
            IRepository<SpGetInventoryTransaction> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedDataModel<SpGetInventoryTransactionDto>> GetPageAsync(InventorySearchDto criteriaModel, Guid organizationId)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            // Build parameters list
            var parameters = new List<SqlParameter>();

            // Get Active Records Only
            parameters.Add(new SqlParameter("@IsDeleted", SqlDbType.Int) { Value = 0 });
            parameters.Add(new SqlParameter("@ProductId", SqlDbType.UniqueIdentifier) { Value = criteriaModel.ProductId });

            // Search Term
            if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
            {
                parameters.Add(new SqlParameter("@BarCode", SqlDbType.NVarChar, 255)
                {
                    Value = criteriaModel.Barcode.Trim()
                });
            }
            else
            {
                parameters.Add(new SqlParameter("@BarCode", SqlDbType.NVarChar, 255)
                {
                    Value = DBNull.Value
                });
            }

            if (criteriaModel.WarehouseId != Guid.Empty)
            {
                parameters.Add(new SqlParameter("@WarehouseId", SqlDbType.UniqueIdentifier)
                {
                    Value = criteriaModel.WarehouseId
                });
            }
            else
            {
                parameters.Add(new SqlParameter("@WarehouseId", SqlDbType.UniqueIdentifier)
                {
                    Value = DBNull.Value
                });
            }

            if (criteriaModel.StartDate.HasValue)
            {
                // Treat the date as already UTC (ignore local timezone)
                var startDateUtc = new DateTime(
                    criteriaModel.StartDate.Value.Year,
                    criteriaModel.StartDate.Value.Month,
                    criteriaModel.StartDate.Value.Day,
                    0, 0, 0, DateTimeKind.Utc);

                parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime2) { Value = startDateUtc });
            }

            if (criteriaModel.EndDate.HasValue)
            {
                // End of day in UTC
                var endDateUtc = new DateTime(
                    criteriaModel.EndDate.Value.Year,
                    criteriaModel.EndDate.Value.Month,
                    criteriaModel.EndDate.Value.Day,
                    23, 59, 59, 999, DateTimeKind.Utc).AddTicks(9999);

                parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime2) { Value = endDateUtc });
            }

            // Execute stored procedure with pagination
            var entitiesList = await _baseRepository.ExecuteStoredProcedureWithPaginationAsync(
                storedProcedureName: "SpGetInventoryTransactions",
                pageNumber: criteriaModel.PageNumber,
                pageSize: criteriaModel.PageSize,
                parameters: parameters.ToArray()
            );

            // Map to DTOs
            var dtoList = _mapper.MapList<SpGetInventoryTransaction, SpGetInventoryTransactionDto>(entitiesList.Items.OrderBy(a => a.CreatedDateUtc));

            return new PaginatedDataModel<SpGetInventoryTransactionDto>(dtoList, entitiesList.TotalRecords, entitiesList.PageNumber, entitiesList.PageSize);
        }
    }
}
