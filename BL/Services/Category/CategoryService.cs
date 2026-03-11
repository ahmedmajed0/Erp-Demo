using BL.Contracts.IMapper;
using BL.Contracts.Services.Category;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Extensions;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Category;
using Resources;
using Serilog;
using Shared.DTOs.Category;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System.Linq.Expressions;

namespace BL.Services.Category
{
    public class CategoryService : BaseService<TbCategory, CategoryDto>, ICategoryService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbCategory> _baseRepository;


        public CategoryService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbCategory> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
        }


        public async Task<PaginatedDataModel<CategoryDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel)
        {
            try
            {
                if (criteriaModel == null)
                    throw new ArgumentNullException(nameof(criteriaModel));

                if (criteriaModel.PageNumber < 1)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

                if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

                // Base filter for active entities
                Expression<Func<TbCategory, bool>> filter = x => x.IsDeleted == false;

                // Apply search term if provided
                if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
                {
                    var term = criteriaModel.SearchTerm.Trim().ToLower();
                    filter = filter.And(x =>
                        (x.NameAr != null && x.NameAr.ToLower().Contains(term)) ||
                        (x.NameEn != null && x.NameEn.ToLower().Contains(term)));
                }

                var categories = await _baseRepository.GetPageAsync(
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize,
                    filter,
                    orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

                var categoriesDtos = _mapper.MapList<TbCategory, CategoryDto>(categories.Items);
                // Pass all required parameters to constructor
                return new PaginatedDataModel<CategoryDto>(
                    categoriesDtos,
                    categories.TotalRecords,
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occurred while getting paginated Categories.");
                throw;
            }
        }
    }
}
