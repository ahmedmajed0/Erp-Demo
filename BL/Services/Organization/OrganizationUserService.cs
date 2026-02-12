using BL.Contracts.IMapper;
using BL.Contracts.Services.Organization;
using Common.Enumerations.Subscription;
using Common.Enumerations.User;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Entities;
using Domains.Entities.Organization;
using Domains.Entities.Package;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Resources;
using Serilog;
using Shared.DTOs.Organization;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Organization
{
    public class OrganizationUserService : IOrganizationUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestContextService _requestContextService;
        private readonly string DefaultPass = "123456";

        public OrganizationUserService(UserManager<ApplicationUser> userManager,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger logger,
            IRequestContextService requestContextService)
        {
            _userManager = userManager;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _requestContextService = requestContextService;
        }


        public async Task<OperationResult> SaveAsync(OrganizationUserDto userDto)
        {
            if (userDto.UserId == Guid.Empty)
                return await CreateAsync(userDto);

            return await UpdateAsync(userDto);
        }

        public async Task<OperationResult> CreateAsync(OrganizationUserDto userDto)
        {
            try
            {
                // ============ 1. check subscription status and max users count ============
                //var subscription = await _unitOfWork.TableRepository<TbSubscription>()
                //    .FindAsyncNoTracking(s => s.OrganizationId == _requestContextService.OrganizationId && s.SubscriptionStatus == SubscriptionStatus.Active);

                //if (subscription == null)
                //{
                //    _unitOfWork.Rollback();
                //    return OperationResult.FailureResult("لا يوجد اشتراك نشط لهذه المنشأة");
                //}

                //// get the plan details to check the max users count
                //var plan = await _unitOfWork.TableRepository<TbPlan>().FindAsyncNoTracking(p => p.Id == subscription.PlanId);

                //if (plan == null)
                //{
                //    _unitOfWork.Rollback();
                //    return OperationResult.FailureResult("الباقة غير موجودة");
                //}

                ////count current users in the organization
                //var currentUsersCount = await _unitOfWork.TableRepository<TbOrganizationUser>().CountAsync(ou => ou.OrganizationId == _requestContextService.OrganizationId);

                //// check if the current users count has reached the max users count allowed by the plan
                //if (currentUsersCount >= plan.MaxUsesrsCount)
                //{
                //    _unitOfWork.Rollback();
                //    return OperationResult.FailureResult(
                //        $"تم الوصول للحد الأقصى من المستخدمين ({plan.MaxUsesrsCount}). " +
                //        $"يرجى ترقية الباقة لإضافة المزيد من المستخدمين."
                //    );
                //}

                await _unitOfWork.BeginTransactionAsync();

                ApplicationUser applicationUser ;

                // 1. تحقق لو المستخدم موجود في النظام
                var existingUser = await _userManager.FindByEmailAsync(userDto.Email);

                if (existingUser != null)
                {
                    // المستخدم موجود، استخدم الحساب الموجود
                    applicationUser = existingUser;
                }
                else
                {
                    // المستخدم مش موجود، اعمل حساب جديد
                    applicationUser = _mapper.MapModel<OrganizationUserDto, ApplicationUser>(userDto);
                    applicationUser.Id = Guid.NewGuid();
                    applicationUser.CreatedBy = Guid.Empty;
                    applicationUser.CreatedDateUtc = DateTime.UtcNow;
                    applicationUser.UserState = UserStateType.Active;

                    var result = await _userManager.CreateAsync(applicationUser, DefaultPass);

                    if (!result.Succeeded)
                    {
                        _unitOfWork.Rollback();
                        return OperationResult.FailureResult(NotifiAndAlertsResources.RegistrationFailed);
                    }
                }

                // 2. تحقق لو المستخدم موجود أصلاً في المنشأة دي
                var existingOrgUser = await _unitOfWork.TableRepository<TbOrganizationUser>()
                    .FindAsyncNoTracking(ou => ou.UserId == applicationUser.Id);

                if (existingOrgUser != null)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult("المستخدم موجود بالفعل في هذه المنشأة");
                }

                // 3. أضف المستخدم للمنشأة
                var organizationUser = new TbOrganizationUser
                {
                    UserId = applicationUser.Id,
                };

                var orgUserResult = await _unitOfWork.TableRepository<TbOrganizationUser>().CreateAsync(organizationUser);

                // 4. تحقق من وجود الدور الوظيفي
                var orgRoleResult = await _unitOfWork.TableRepository<TbOrganizationRole>().FindAsyncNoTracking(r => r.RoleId == userDto.RoleId);

                if (orgRoleResult == null)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult("الدور الوظيفي غير موجود في هذه المنشأة");
                }

                // 5. اربط المستخدم بالدور الوظيفي داخل المنشأة
                var organizationUserRole = new TbOrganizationUserRole
                {
                    Id = Guid.NewGuid(),
                    UserId = applicationUser.Id,
                    RoleId = userDto.RoleId
                };

                await _unitOfWork.TableRepository<TbOrganizationUserRole>().CreateAsync(organizationUserRole);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(
                    existingUser != null
                        ? "تم إضافة المستخدم للمنشأة بنجاح"
                        : NotifiAndAlertsResources.RegistrationSuccessful
                );
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error creating organization user");
                return OperationResult.FailureResult("حدث خطأ أثناء إضافة المستخدم");
            }
        }

        public async Task<OperationResult> UpdateAsync(OrganizationUserDto userDto)
        {
            try
            {

                await _unitOfWork.BeginTransactionAsync();


                // 1. تحقق لو المستخدم موجود في النظام
                var user = await _userManager.FindByEmailAsync(userDto.Email);
                if(user == null) 
                    return OperationResult.FailureResult(UserResources.UserNotFound);

                user.FirstName = userDto.FirstName;
                user.LastName = userDto.LastName;

                var result = await _userManager.UpdateAsync(user);

                // check if the role changed or not 

                var oldOrgUserRole = await _unitOfWork.TableRepository<TbOrganizationUserRole>().FindAsync(a => a.UserId == user.Id);

                if(oldOrgUserRole.RoleId != userDto.RoleId)
                {
                    oldOrgUserRole.RoleId = userDto.RoleId;
                    await _unitOfWork.TableRepository<TbOrganizationUserRole>().UpdateAsync(oldOrgUserRole);
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult(NotifiAndAlertsResources.SavedSuccessfully);
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error creating organization user");
                return OperationResult.FailureResult("حدث خطأ أثناء إضافة المستخدم");
            }
        }

        public async Task<OrganizationUserDto> FindByIdAsync(Guid id)
        {
            try
            {
                // جيب المستخدم من TbOrganizationUser
                var organizationUser = await _unitOfWork.TableRepository<TbOrganizationUser>().FindAsyncNoTracking(ou => ou.UserId == id);

                if (organizationUser == null)
                    return null;

                var user = await _userManager.FindByIdAsync(organizationUser.UserId.ToString());

                // Map للـ DTO
                var dto = _mapper.MapModel<ApplicationUser, OrganizationUserDto>(user);
                dto.UserId = user.Id;

                // جيب الأدوار الوظيفية للمستخدم في المنشأة دي
                var orgUserRole = await _unitOfWork.TableRepository<TbOrganizationUserRole>().FindAsyncNoTracking(ur => ur.UserId == id);

                if(orgUserRole == null)
                {
                    throw new Exception("No role found for organization user");
                }

                // أضف الأدوار الوظيفية
                dto.RoleId = orgUserRole.RoleId;

                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error finding organization user by id");
                return null;
            }
        }

        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            try
            {

                var orgUser = await _unitOfWork.TableRepository<TbOrganizationUser>().FindAsync(a => a.UserId == id);
                if(orgUser == null)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.DeleteFailed);

                await _unitOfWork.TableRepository<TbOrganizationUser>().DeleteAsync(orgUser.Id);

                var orgUserRole = await _unitOfWork.TableRepository<TbOrganizationUserRole>().FindAsync(a => a.UserId == id);
                if(orgUserRole == null)
                    return OperationResult.FailureResult(NotifiAndAlertsResources.DeleteFailed);

                await _unitOfWork.TableRepository<TbOrganizationUserRole>().DeleteAsync(orgUserRole.Id);


                return OperationResult.SuccessResult(NotifiAndAlertsResources.DeletedSuccessfully);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while deleteing user");
                return OperationResult.FailureResult(NotifiAndAlertsResources.DeleteFailed);
            }
        }
    }
}
