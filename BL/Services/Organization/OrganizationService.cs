using BL.Contracts.GeneralService.CMS;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Package;
using BL.Contracts.Services.Subscription;
using BL.Services.Base;
using BL.Services.Client;
using BL.Services.Package;
using BL.Services.Subscription;
using Common.Enumerations.Organization;
using DAL.Contracts.Repositories;
using Domains.Entities.Organization;
using Domains.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Resources;
using Serilog;
using Shared.DTOs.Organization;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Organization
{
    public class OrganizationService : BaseService<TbOrganization, OrganizationDto>, IOrganizationService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IPlanService _planService;
        private readonly IClientService _clientService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly ITableRepository<TbOrganization> _baseRepository;

        public OrganizationService(
            ILogger logger,
            IBaseMapper mapper,
            IPlanService planService,
            IClientService clientService,
            IFileUploadService fileUploadService,
            ISubscriptionService subscriptionService,
            IChartOfAccountService chartOfAccountService,
            ITableRepository<TbOrganization> baseRepository)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _planService = planService;
            _clientService = clientService;
            _baseRepository = baseRepository;
            _fileUploadService = fileUploadService;
            _subscriptionService = subscriptionService;
            _chartOfAccountService = chartOfAccountService;
        }

        public async Task<IEnumerable<OrganizationDto>> GetAllAsync(Guid userId)
        {
            try
            {
                var client =await _clientService.FindByUserIdAsync(userId);
                var organizationEntities =await _baseRepository.GetAsync(a => a.ClientId == client.Id);

                var dtos = _mapper.MapList<TbOrganization, OrganizationDto>(organizationEntities);
                return dtos;

            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ErrorProcessingFreeSubscription);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.FreeSubscription), ex);
            }

        }

        public async Task<List<Guid>> GetUserOrganizationIdsAsync(Guid userId)
        {
            try
            {
                // here i must take into consideration if it is not the client but the user he added it 
                var client =await _clientService.FindByUserIdAsync(userId);
                if (client == null) throw new ArgumentException(UserResources.UserNotFound, nameof(client));
                var clientOrganizationsIds =(await _baseRepository.GetAsync(a =>  a.ClientId == client.Id)).Select( a => a.Id).ToList();

                return clientOrganizationsIds;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ErrorProcessingFreeSubscription);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Organization), ex);
            }
        }
        public  async Task<OperationResult> SaveAsync(OrganizationDto dto,IFormFile file, Guid userId)
        {
            try
            {
                var client =await _clientService.FindByUserIdAsync(userId);
                if(client == null) throw new ArgumentException(UserResources.UserNotFound, nameof(client));

                if(file != null)
                {
                    dto.ImagePath = await _fileUploadService.UploadFileAsync(file, "Logo");
                }

                dto.ClientId = client.Id;
                dto.OrganizationStatus = OrganizationStatus.Active;
                var entity = _mapper.MapModel<OrganizationDto, TbOrganization>(dto);
                var result = await _baseRepository.SaveAsync(entity, userId);

                if (result.Success)
                    await _chartOfAccountService.CreateDefaultIFRSAccountsAsync(result.Id, userId);

                return new OperationResult
                {
                    Success = true,
                    Message = NotifiAndAlertsResources.SavedSuccessfully
                };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ErrorProcessingFreeSubscription);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Organization), ex);
            }
        }

        public async Task<bool> ClientHasAccessAsync(Guid organizationId, Guid userId)
        {
            try
            {
                var client =await _clientService.FindByIdAsync(userId);
                if (client == null) throw new ArgumentException(UserResources.UserNotFound, nameof(client));
                var clientOrganization =(await _baseRepository.GetAsync(a => a.Id == organizationId && a.ClientId == client.Id)).FirstOrDefault();

                return clientOrganization == null ? false : true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ErrorProcessingFreeSubscription);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.Organization), ex);
            }
        }

    }
}
