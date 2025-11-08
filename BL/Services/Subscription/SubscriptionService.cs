
using BL.Contracts.GeneralService.UserManagement;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Package;
using BL.Contracts.Services.Subscription;
using BL.Services.Base;
using BL.Services.Client;
using BL.Services.Package;
using Common.Enumerations.Organization;
using Common.Enumerations.Subscription;
using DAL.Contracts.UnitOfWork;
using DAL.UnitOfWork;
using DocumentFormat.OpenXml.Spreadsheet;
using Domains.Entities;
using Domains.Entities.Organization;
using Domains.Entities.Package;
using Domains.Entities.Warehouse;
using Domains.Identity;
using Microsoft.EntityFrameworkCore;
using Resources;
using Serilog;
using Shared.DTOs.Organization;
using Shared.DTOs.Package;
using Shared.DTOs.Subscription;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Subscription
{
    public class SubscriptionService : BaseService<TbSubscription, SubscriptionDto>, ISubscriptionService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPlanService _planService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly IUserRegistrationService _userRegistrationService;
        public SubscriptionService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IPlanService planService,
            IChartOfAccountService chartOfAccountService,
            IUserRegistrationService userRegistrationService)
            : base(unitOfWork.TableRepository<TbSubscription>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _planService = planService;
            _chartOfAccountService = chartOfAccountService;
            _userRegistrationService = userRegistrationService;
        }
        public async Task<SubscriptionResult> StartFreeTrailAsync(FreePlanSubscripeDto dto)
        {
            try
            {
                var plan = await _planService.GettFreePlanAsync();

                if (plan == null)
                {
                    return new SubscriptionResult
                    {
                        Success = false,
                        Message = "No free plan exists",
                    };
                }

                await _unitOfWork.BeginTransactionAsync();

                var registerResult = await _userRegistrationService.RegisterClientAsync(dto.Client);

                if (!registerResult.Success)
                {
                    return new SubscriptionResult
                    {
                        Success = false,
                        Message = registerResult.Message,
                        Errors = registerResult.Errors,
                    };
                }

                var client = new TbClient
                {
                    ApplicationUserId = registerResult.UserId,
                };

                var userId = Guid.Parse(registerResult.UserId);

                var clientResult = await _unitOfWork.TableRepository<TbClient>().SaveAsync(client, userId);

                dto.Organization.ClientId = clientResult.Id;
                var organization = _mapper.MapModel<OrganizationDto, TbOrganization>(dto.Organization);
                var organizatioResult = await _unitOfWork.TableRepository<TbOrganization>().SaveAsync(organization, userId);

                if(organizatioResult.Success)
                    await _chartOfAccountService.CreateDefaultIFRSAccountsAsync(organizatioResult.Id, userId);

                var subscription = new TbSubscription
                {
                    OrganizationId = organizatioResult.Id,
                    PlanId = plan.Id,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(14),
                    SubscriptionStatus = SubscriptionStatus.FreeTrial,
                };
                await _unitOfWork.TableRepository<TbSubscription>().SaveAsync(subscription, userId);

                await _unitOfWork.CommitAsync();

                return new SubscriptionResult
                {
                    Success = true,
                    Message = ErpResources.SuccessfullFreeSubscription,
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, ErpResources.ErrorProcessingFreeSubscription);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.FreeSubscription), ex);
            }

        }
        public async Task CheckForExpiredSubscriptionsAsync(Guid userId)
        {
            var client = (await _unitOfWork.TableRepository<TbClient>().GetAsync(a => a.ApplicationUserId == userId.ToString())).FirstOrDefault();
            if (client == null) throw new ArgumentException(UserResources.UserNotFound, nameof(client));

            var now = DateTime.UtcNow;

            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var clientOrganizations = await _unitOfWork.TableRepository<TbOrganization>().GetAsync(a => a.ClientId == client.Id);

                foreach (var organization in clientOrganizations)
                {
                    var expiredSubscriptions = await _unitOfWork.TableRepository<TbSubscription>().GetAsync(a => a.OrganizationId == organization.Id &&
                                                                  a.EndDate < now && a.SubscriptionStatus != SubscriptionStatus.Expired);

                    foreach (var sub in expiredSubscriptions)
                    {
                        sub.SubscriptionStatus = SubscriptionStatus.Expired;
                        await _unitOfWork.TableRepository<TbSubscription>().SaveAsync(sub, Guid.Empty);
                    }

                    // here check if the organization has active subscription or not to update the status of it
                    var activeSubscriptions = (await _unitOfWork.TableRepository<TbSubscription>().GetAsync(a => a.OrganizationId == organization.Id &&
                                               a.SubscriptionStatus == SubscriptionStatus.Active)).Count();

                    if (activeSubscriptions == 0)
                    {
                        organization.OrganizationStatus = OrganizationStatus.Stopped;
                        await _unitOfWork.TableRepository<TbOrganization>().SaveAsync(organization, Guid.Empty);
                    }
                }

                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, ErpResources.CheckForExpiredSubscriptions);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.CheckForExpiredSubscriptions), ex);
            }

        }

        public async Task<OperationResult> ClientCanAddNewWarehouseAsync(Guid organizationId, Guid userId)
        {
            var client = (await _unitOfWork.TableRepository<TbClient>().GetAsync(a => a.ApplicationUserId == userId.ToString())).FirstOrDefault();
            if (client == null) throw new ArgumentException(UserResources.UserNotFound, nameof(client));
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));

            try
            {
                var currentSubscription = (await _unitOfWork.TableRepository<TbSubscription>().GetAsync(a => a.OrganizationId == organizationId && a.SubscriptionStatus ==  SubscriptionStatus.Active)).FirstOrDefault();

                if (currentSubscription.EndDate < DateTime.Now)
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.YourSubscriptionisExpired,
                    };

                var plan = (await _unitOfWork.TableRepository<TbPlan>().GetAsync(a => a.Id == currentSubscription.PlanId)).FirstOrDefault();
                var organizationWarehouses = await _unitOfWork.TableRepository<TbWarehouse>().GetAsync(a => a.OrganizationId == organizationId);

                if(organizationWarehouses.Count() >= plan.MaxWarehousesCount)
                {
                    return new OperationResult
                    {
                        Success = false,
                        Message = ErpResources.WarehousesReachedMaxNumbers,
                    };
                }

                return new OperationResult { Success = true };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.CheckClientHaveEnoughWarehousesToAdd);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.CheckClientHaveEnoughWarehousesToAdd), ex);
            }
        }
    }
}
