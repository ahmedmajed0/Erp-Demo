using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Unit;
using BL.Extensions;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Unit;
using Resources;
using Serilog;
using Shared.DTOs.Unit;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System.Linq.Expressions;

namespace BL.Services.Unit
{
    public class UnitService : BaseService<TbUnit, UnitDto>, IUnitService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbUnit> _baseRepository;

        public UnitService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbUnit> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }

        public async Task<PaginatedDataModel<UnitDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel)
        {
            try
            {
                if (criteriaModel == null)
                    throw new ArgumentNullException(nameof(criteriaModel));
                if (criteriaModel.PageNumber < 1)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);
                if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

                Expression<Func<TbUnit, bool>> filter = x => x.IsDeleted == false;

                if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
                {
                    var term = criteriaModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.NameAr != null && x.NameAr.ToLower().Contains(term)) ||
                        (x.NameEn != null && x.NameEn.ToLower().Contains(term)));
                }

                var result = await _baseRepository.GetPageAsync(
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize,
                    filter,
                    orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

                var unitsDtos = _mapper.MapList<TbUnit, UnitDto>(result.Items);

                return new PaginatedDataModel<UnitDto>(
                    unitsDtos,
                    result.TotalRecords,
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occurred while getting paginated units.");
                throw;
            }
        }
    }
}
