using BL.Contracts.IMapper;
using BL.Contracts.Services.Organization;
using BL.Extensions;
using DAL.Contracts.Repositories;
using Domains.Views.Organization;
using Domains.Views.Product;
using Resources;
using Serilog;
using Shared.DTOs.Organization;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System.Linq.Expressions;

namespace BL.Services.Organization
{
    public class VwOrganizationRoleService : IVwOrganizationRoleService
    {
        private readonly IRepository<VwOrganizationRole> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwOrganizationRoleService(
            IRepository<VwOrganizationRole> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PaginatedDataModel<VwOrganizationRoleDto>> GetPageAsync(BaseSearchCriteriaModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwOrganizationRole, bool>> filter = x => x.IsDeleted == false;

            // Search specifically in ProductName field
            if (!string.IsNullOrWhiteSpace(searchModel.SearchTerm))
            {
                var searchTerm = searchModel.SearchTerm.Trim().ToLower();
                filter = filter.And(x => x.Name != null && x.Name.ToLower().Contains(searchTerm));
            }



            var roles = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var productsDtos = _mapper.MapList<VwOrganizationRole, VwOrganizationRoleDto>(roles.Items);

            return new PaginatedDataModel<VwOrganizationRoleDto>(
                productsDtos,
                roles.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }

        public async Task<IEnumerable<VwOrganizationRoleDto>> GetAllAsync()
        {
            try
            {
                var entities = await _baseRepository.GetAllAsync();
                return _mapper.MapList<VwOrganizationRole, VwOrganizationRoleDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while getting all organization roles");
                throw;
            }
        }
    }
}
