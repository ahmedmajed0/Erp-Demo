using BL.Contracts.IMapper;
using BL.Contracts.Services.Package;
using BL.Services.Base;
using Common.Enumerations.Plan;
using DAL.Contracts.Repositories;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Package;
using Resources;
using Serilog;
using Shared.DTOs.Package;
using System.Threading.Tasks;

namespace BL.Services.Package
{
    public class PlanService : BaseService<TbPlan, PlanDto>, IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPlanFieldsService _packageFieldService;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;

        public PlanService(IUnitOfWork unitOfWork,
            IPlanFieldsService packageFieldService,
            IBaseMapper mapper,
            ILogger logger)
            : base(unitOfWork.TableRepository<TbPlan>(), mapper)
        {
            _unitOfWork = unitOfWork;
            _packageFieldService = packageFieldService;
            _mapper = mapper;
            _logger = logger;
        }

        public new async Task<IEnumerable<PlansWithFieldsDto>> GetAllAsync()
        {
            try
            {
                var plansEntites =await _unitOfWork.TableRepository<TbPlan>().GetAllAsync();
                var plansDtos = _mapper.MapList<TbPlan, PlanDto>(plansEntites);
                var plansWithFields = new List<PlansWithFieldsDto>();

                foreach (var package in plansDtos)
                {
                    var packageFields =(await _packageFieldService.GetFieldsByPackageIdAsync(package.Id)).ToList(); // You'd need this service method
                    plansWithFields.Add(new PlansWithFieldsDto
                    {
                        Plan = package,
                        PlanFields = packageFields
                    });
                }

                return plansWithFields;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ValidationResources.ErrorProcessingEvent);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, GeneralResources.Packages), ex);
            }
        }

        public async Task<PlanDto> GettFreePlanAsync()
        {
            var planEntity =(await _unitOfWork.TableRepository<TbPlan>().GetAsync(a => a.PlanType == PlanType.Free)).FirstOrDefault();
            var palnDto = _mapper.MapModel<TbPlan, PlanDto>(planEntity);
            return palnDto;
        }
        public async Task<bool> SaveAsync(PlansWithFieldsDto dto, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {


                await _unitOfWork.BeginTransactionAsync();

                bool IsSuccess = false;
                if (dto.Plan.Id == Guid.Empty)
                    IsSuccess = await CreateAsync(dto, userId);
                else
                    IsSuccess = await UpdateAsync(dto, userId);


                await _unitOfWork.CommitAsync();
                //return eventSaved & speakerSaved;

                return IsSuccess;
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                // Log the exception and rethrow it
                _logger.Error(ex, ValidationResources.ErrorProcessingEvent);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, GeneralResources.Packages), ex);

            }
        }

        private async Task<bool> CreateAsync(PlansWithFieldsDto dto, Guid userId)
        {

            var entity = _mapper.MapModel<PlanDto, TbPlan>(dto.Plan);
            var package =await _unitOfWork.TableRepository<TbPlan>().CreateAsync(entity, userId);

            var fieldsEntities = _mapper.MapList<PlanFieldDto, TbPlanField>(dto.PlanFields);
            if (fieldsEntities.Any())
            {
                foreach (var field in fieldsEntities)
                    field.PackageId = package.Id;

                await _unitOfWork.TableRepository<TbPlanField>().AddRangeAsync(fieldsEntities, userId);
            }

            return package.Success;
        }

        private async Task<bool> UpdateAsync(PlansWithFieldsDto dto, Guid userId)
        {

            var entity = _mapper.MapModel<PlanDto, TbPlan>(dto.Plan);
            var package =await _unitOfWork.TableRepository<TbPlan>().UpdateAsync(entity, userId);

            if (dto.PlanFields.Any())
            {
                foreach (var field in dto.PlanFields)
                {
                    field.PackageId = package.Id;
                }
            }

            var dbOldFields =await _packageFieldService.GetFieldsByPackageIdAsync(package.Id);

            foreach (var field in dto.PlanFields)
            {
                // this function will decide if the id is empty will add it , and if it has value it will update it
                await _packageFieldService.SaveAsync(field, userId);
            }

            foreach (var oldField in dbOldFields)
            {
                var result = dto.PlanFields.FirstOrDefault(a => a.Id == oldField.Id);
                if (result == null)
                    await _packageFieldService.DeleteAsync(oldField.Id, userId);
            }

            return package.Success;
        }

    }
}
