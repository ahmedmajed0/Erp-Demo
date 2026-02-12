using BL.Contracts.IMapper;
using BL.Contracts.Services.Organization;
using BL.Extensions;
using DAL.Contracts.Repositories;
using Domains.Views.Organization;
using Resources;
using Serilog;
using Shared.DTOs.Organization;
using Shared.DTOs.User.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Organization
{
    public class VwOrganizationUserService : IVwOrganizationUserService
    {
        private readonly IRepository<VwOrganizationUser> _baseRepository;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public VwOrganizationUserService(
            IRepository<VwOrganizationUser> baseRepository,
            IBaseMapper mapper,
            ILogger logger)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PaginatedDataModel<VwOrganizationUserDto>> GetPageAsync(UserSearchDto searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            if (searchModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (searchModel.PageSize < 1 || searchModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(searchModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<VwOrganizationUser, bool>> filter = x => true;

            // Search specifically in FirstName field
            if (!string.IsNullOrWhiteSpace(searchModel.FirstName))
            {
                var productNameTerm = searchModel.FirstName.Trim().ToLower();
                filter = filter.And(x => x.FirstName != null && x.FirstName.ToLower().Contains(productNameTerm));
            }

            // Search specifically in LastName field
            if (!string.IsNullOrWhiteSpace(searchModel.LastName))
            {
                var barcodeTerm = searchModel.LastName.Trim().ToLower();
                filter = filter.And(x => x.LastName != null && x.LastName.ToLower().Contains(barcodeTerm));
            }

            // Search specifically in Email field
            if (!string.IsNullOrWhiteSpace(searchModel.Email))
            {
                var barcodeTerm = searchModel.Email.Trim().ToLower();
                filter = filter.And(x => x.Email != null && x.Email.ToLower().Contains(barcodeTerm));
            }

            // Search specifically in Email field
            if (!string.IsNullOrWhiteSpace(searchModel.Phone))
            {
                var barcodeTerm = searchModel.Phone.Trim().ToLower();
                filter = filter.And(x => x.PhoneNumber != null && x.PhoneNumber.ToLower().Contains(barcodeTerm));
            }


            var roles = await _baseRepository.GetPageAsync(
                searchModel.PageNumber,
                searchModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var productsDtos = _mapper.MapList<VwOrganizationUser, VwOrganizationUserDto>(roles.Items);

            return new PaginatedDataModel<VwOrganizationUserDto>(
                productsDtos,
                roles.TotalRecords,
                searchModel.PageNumber,
                searchModel.PageSize);
        }
    }
}
