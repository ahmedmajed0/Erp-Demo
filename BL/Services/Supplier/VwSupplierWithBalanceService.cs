using BL.Contracts.IMapper;
using BL.Contracts.Services.Supplier;
using BL.Extensions;
using DAL.Contracts.Repositories;
using Domains.Views.Customer;
using Domains.Views.Supplier;
using Resources;
using Serilog;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Linq.Expressions;

namespace BL.Services.Supplier
{

    public class VwSupplierWithBalanceService : IVwSupplierWithBalanceService
    {

        private readonly IRepository<VwSupplierWithBalance> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwSupplierWithBalanceService(
            IRepository<VwSupplierWithBalance> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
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
                            (x.Name != null && x.Name.ToLower().Contains(name)));
                    }

                    if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                    {
                        var referenceCode = searchModel.ReferenceCode.Trim().ToLower();
                        filter = filter.And(x =>
                            (x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(referenceCode)));
                    }
                }

                var result = await _baseRepository.GetPageAsync(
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

        public async Task<VwSupplierWithBalanceDto> FindBySupplierIdAsync(Guid supplierId)
        {
            if (supplierId == Guid.Empty)
                throw new ArgumentException("Invalid SupplierId", nameof(supplierId));

            var entity = await _baseRepository.FindAsync(x => x.Id == supplierId && x.IsDeleted == false);
            if (entity == null)
            {
                throw new KeyNotFoundException("Supplier Not Found");
            }
            var dto = _mapper.MapModel<VwSupplierWithBalance, VwSupplierWithBalanceDto>(entity);
            return dto;
        }
    }
}
