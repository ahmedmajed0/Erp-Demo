using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Tax;
using BL.Services.Base;
using Common.Enumerations.Tax;
using DAL.Contracts.Repositories;
using Domains.Entities.Tax;
using Resources;
using Serilog;
using Shared.DTOs.Tax;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System.Linq.Expressions;

namespace BL.Services.Tax
{

    public class TaxService : BaseService<TbTax, TaxDto>, ITaxService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbTax> _baseRepository;
        private readonly IOrganizationAccountingSettingService _orgAccountingSettingService;


        public TaxService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbTax> baseRepository,
            IOrganizationAccountingSettingService orgAccountingSettingService)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
            _orgAccountingSettingService = orgAccountingSettingService;
        }

        public async Task<PaginatedDataModel<TaxDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel)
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
                Expression<Func<TbTax, bool>> filter = x => x.IsDeleted == false;

                // Apply search term if provided
                if (!string.IsNullOrWhiteSpace(criteriaModel.SearchTerm))
                {
                    string searchTerm = criteriaModel.SearchTerm.Trim().ToLower();
                    filter = x => x.IsDeleted == false && (x.NameAr != null && x.NameAr.ToLower().Contains(searchTerm) ||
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
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occurred while getting paginated taxes.");
                throw;
            }
        }

        public new async Task<OperationResult> SaveAsync(TaxDto dto)
        {
            try
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                if (!dto.AllowAccountOverride)
                {
                    var taxAccountSetting = await _orgAccountingSettingService.GetOrganizationAccountingSettingsAsync();
                    dto.AccountId = dto.Type == TaxType.Sales ? taxAccountSetting.OutputVATAccountId : taxAccountSetting.InputVATAccountId;
                }

                var entity = _mapper.MapModel<TaxDto, TbTax>(dto);

                await _baseRepository.SaveAsync(entity);
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occurred while saving tax.");
                return OperationResult.FailureResult();
            }
        }
    }
}
