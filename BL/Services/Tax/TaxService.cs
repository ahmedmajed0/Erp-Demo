using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Tax;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using DAL.Models;
using Domains.Entities.Product;
using Domains.Entities.Tax;
using Resources;
using Serilog;
using Shared.DTOs.Product;
using Shared.DTOs.Tax;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Tax
{

    public class TaxService : BaseService<TbTax, TaxDto>, ITaxService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IClientService _clientService;
        private readonly IOrganizationService _organizationService;
        private readonly ITableRepository<TbTax> _baseRepository;


        public TaxService(
            ILogger logger,
            IBaseMapper mapper,
            IClientService clientService,
            IOrganizationService organizationService,
            ITableRepository<TbTax> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _clientService = clientService;
            _baseRepository = baseRepository;
            _organizationService = organizationService;
        }


        public async Task<bool> SaveAsync(TaxDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                dto.OrganizationId = organizationId;
                var entity = _mapper.MapModel<TaxDto, TbTax>(dto);
                var result = await _baseRepository.SaveAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, GeneralResources.Taxes);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, GeneralResources.Taxes), ex);
            }
        }

        public async Task<PaginatedDataModel<TaxDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId)
        {
            if (criteriaModel == null)
                throw new ArgumentNullException(nameof(criteriaModel));

            if (criteriaModel.PageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

            if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

            // Base filter for active entities
            Expression<Func<TbTax, bool>> filter = x => x.OrganizationId == organizationId && x.IsDeleted == false;

            // Apply search term if provided
            if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
            {
                string searchTerm = criteriaModel.SearchTerm.Trim().ToLower();
                filter = x => x.OrganizationId == organizationId && x.IsDeleted == false && (x.NameAr != null && x.NameAr.ToLower().Contains(searchTerm) ||
                              x.NameEn != null && x.NameEn.ToLower().Contains(searchTerm));
            }

            var categories = await _baseRepository.GetPageAsync(
                criteriaModel.PageNumber,
                criteriaModel.PageSize,
                filter,
                orderBy: i => i.OrderByDescending(q => q.CreatedDateUtc));

            var categoriesDtos = _mapper.MapList<TbTax, TaxDto>(categories.Items);
            // Pass all required parameters to constructor
            return new PaginatedDataModel<TaxDto>(
                categoriesDtos,
                categories.TotalRecords,
                criteriaModel.PageNumber,
                criteriaModel.PageSize);
        }
        public async Task<IEnumerable<TaxDto>> GetAllAsync(Guid organizationId)
        {
            try
            {
                if (organizationId == Guid.Empty) throw new ArgumentException(ValidationResources.ValueCannotBeNullOrEmpty, nameof(organizationId));

                var entities = await _baseRepository.GetAsync(a => a.OrganizationId == organizationId);
                var dtos = _mapper.MapList<TbTax, TaxDto>(entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, GeneralResources.Taxes);
                throw new Exception(string.Format(ValidationResources.GetAllError, GeneralResources.Taxes), ex);
            }
        }
    }
}
