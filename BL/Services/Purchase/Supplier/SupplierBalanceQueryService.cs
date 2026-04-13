using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.Supplier;
using BL.Extensions;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Procedures.Supplier;
using Domains.Views.Purchase.Supplier;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.Supplier;
using Shared.GeneralModels.PaginationModels;
using System.Data;
using System.Linq.Expressions;

namespace BL.Services.Purchase.Supplier
{
    public class SupplierBalanceQueryService : ISupplierBalanceQueryService
    {

        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestContextService _requestContextService;

        public SupplierBalanceQueryService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IRequestContextService requestContextService)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContextService = requestContextService;
        }

        public async Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto criteriaModel)
        {
            try
            {
                if (criteriaModel == null)
                    throw new ArgumentNullException(nameof(criteriaModel));

                if (criteriaModel.PageNumber < 1)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

                if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

                var searchModel = criteriaModel as SupplierSearchDto;

                Expression<Func<VwSupplierWithBalance, bool>> filter = x => x.IsDeleted == false;

                if (searchModel != null)
                {
                    if (!string.IsNullOrWhiteSpace(searchModel.Name))
                    {
                        var name = searchModel.Name.Trim().ToLower();
                        filter = filter.And(x =>
                            x.Name != null && x.Name.ToLower().Contains(name));
                    }

                    if (searchModel.Status.HasValue)
                    {
                        filter = filter.And(x => x.Status == searchModel.Status.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                    {
                        var referenceCode = searchModel.ReferenceCode.Trim().ToLower();
                        filter = filter.And(x =>
                            x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(referenceCode));
                    }
                }

                var result = await _unitOfWork.Repository<VwSupplierWithBalance>().GetPageAsync(
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize,
                    filter,
                    orderBy: q => q.OrderByDescending(x => x.CreatedDateUtc));

                var dtos = _mapper.MapList<VwSupplierWithBalance, VwSupplierWithBalanceDto>(result.Items);

                return new PaginatedDataModel<VwSupplierWithBalanceDto>(
                    dtos,
                    result.TotalRecords,
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occurred while getting paginated suppliers with balances.");
                throw;
            }
        }

        public async Task<VwSupplierWithBalanceDto> GetSupplierWithBalanceByIdAsync(Guid supplierId)
        {
            if (supplierId == Guid.Empty)
                throw new ArgumentException("Invalid SupplierId", nameof(supplierId));

            var entity = await _unitOfWork.Repository<VwSupplierWithBalance>().FindAsync(x => x.Id == supplierId && x.IsDeleted == false);
            if (entity == null)
            {
                throw new KeyNotFoundException("Supplier Not Found");
            }
            var dto = _mapper.MapModel<VwSupplierWithBalance, VwSupplierWithBalanceDto>(entity);
            return dto;
        }


        public async Task<SpSupplierFinancialSummaryDto> GetFinancialSummaryAsync(Guid supplierId)
        {
            try
            {
                // Build parameters list
                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier) { Value = _requestContextService.OrganizationId },
                    new SqlParameter("@SupplierId ", SqlDbType.UniqueIdentifier) { Value = supplierId }
                };

                // Execute stored procedure
                var entity = (await _unitOfWork.Repository<SpSupplierFinancialSummary>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpSupplierFinancialSummary",
                    parameters: parameters.ToArray()
                )).FirstOrDefault();

                var dto = _mapper.MapModel<SpSupplierFinancialSummary, SpSupplierFinancialSummaryDto>(entity);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in FindByCustomerIdAsync for SupplierId: ", supplierId);
                throw new ApplicationException("An error occurred while retrieving supplier financial summary.", ex);
            }

        }
    }

}
