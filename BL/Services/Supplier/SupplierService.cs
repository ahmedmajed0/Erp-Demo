using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Supplier;
using BL.Services.Base;
using Common.Enumerations.ReferenceCodeCounter;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Supplier;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Supplier
{
    public class SupplierService : BaseService<TbSupplier, SupplierDto>, ISupplierService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOpeningBalanceService _openingBalanceService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public SupplierService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IOpeningBalanceService openingBalanceService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbSupplier>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _openingBalanceService = openingBalanceService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        public new async Task<SupplierDto> FindByIdAsync(Guid id)
        {
            try
            {
                var entity = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(id);
                var dto = _mapper.MapModel<TbSupplier, SupplierDto>(entity);

                var supplierBalance = await _unitOfWork.TableRepository<TbSupplierBalance>().FindAsyncNoTracking(a => a.SupplierId == id);
                dto.OpeningBalance = supplierBalance != null ?  supplierBalance.OpeningBalance : 0;
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error in supplier FindByIdAsync id {id}");
                return null;
            }
        }

        public new async Task<OperationResult> SaveAsync(SupplierDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            try
            {
                if (dto.Id == Guid.Empty)
                    return await CreateAsync(dto);
                else
                    return await UpdateAsync(dto);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in SaveAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        private new async Task<OperationResult> CreateAsync(SupplierDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var supplierEntity = _mapper.MapModel<SupplierDto, TbSupplier>(dto);
                supplierEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.Supplier);
                var supplierResult = await _unitOfWork.TableRepository<TbSupplier>().CreateAsync(supplierEntity);

                //Create the customer balance record             
                if (dto.OpeningBalance != 0)
                {
                    SupplierOpeningBalancesRequestDto request = new SupplierOpeningBalancesRequestDto
                    {
                        TransactionDate = DateTime.Now,
                        Items = new List<SupplierOpeningBalanceDto>
                        {
                            new SupplierOpeningBalanceDto
                            {
                                SupplierId = supplierResult.Id,
                                Amount = dto.OpeningBalance
                            }
                        }
                    };

                    var openingBalanceResult = await _openingBalanceService.AddSuppliersOpeningBalancesEntryAsync(request);
                    if (!openingBalanceResult.Success)
                    {
                        _unitOfWork.Rollback();
                        return OperationResult.FailureResult(openingBalanceResult.Message);
                    }
                }


                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in supplier SaveAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult(NotifiAndAlertsResources.SaveFailed);
            }
        }

        private new async Task<OperationResult> UpdateAsync(SupplierDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var supplierEntity = _mapper.MapModel<SupplierDto, TbSupplier>(dto);
                var supplierResult = await _unitOfWork.TableRepository<TbSupplier>().UpdateAsync(supplierEntity);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in supplier SaveAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult(NotifiAndAlertsResources.SaveFailed);
            }
        }


        //Heloer Methods
        //private async Task<string> GenerateNextReferenceCodeAsync()
        //{
        //    // YY two digits
        //    var prefix = $"{ReferenceCodePrefixes.Supplier}{ReferenceCodePrefixes.Separator}";

        //    // Get last reference for this year
        //    var existing = (await _unitOfWork.TableRepository<TbSupplier>()
        //        .GetAsync(a => a.IsDeleted == false && a.ReferenceCode.StartsWith(prefix)))
        //        .OrderByDescending(t => t.CreatedDateUtc)
        //        .FirstOrDefault();


        //    int nextNumber = 1;
        //    if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
        //    {
        //        var parts = existing.ReferenceCode.Split(ReferenceCodePrefixes.Separator);
        //        if (parts.Length >= 2 && int.TryParse(parts.Last(), out int parsed))
        //        {
        //            nextNumber = parsed + 1;
        //        }
        //    }
        //    return $"{ReferenceCodePrefixes.Supplier}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        //}
    }
}
