using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Purchase.Supplier;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Extensions;
using BL.Services.Base;
using Common.Enumerations;
using Common.Enumerations.ReferenceCodeCounter;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Purchase.Supplier;
using Domains.Procedures.Supplier;
using Domains.Views.Purchase.Supplier;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;
using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.Supplier;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using System.Data;
using System.Linq.Expressions;

namespace BL.Services.Purchase.Supplier
{
    public class SupplierService : BaseService<TbSupplier, SupplierDto>, ISupplierService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOpeningBalanceService _openingBalanceService;
        private readonly IRequestContextService _requestContextService;
        private readonly ISupplierBalanceService _supplierBalanceService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public SupplierService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IOpeningBalanceService openingBalanceService,
            IRequestContextService requestContextService,
            IReferenceCodeSequenceService referenceCodeSequenceService,
            ISupplierBalanceService supplierBalanceService)
            : base(unitOfWork.TableRepository<TbSupplier>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _openingBalanceService = openingBalanceService;
            _requestContextService = requestContextService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
            _supplierBalanceService = supplierBalanceService;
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
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        public async Task<OperationResult> ChangeActivationStatusAsync(Guid supplierId, ActivationStatus status)
        {
            try
            {
                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindByIdAsync(supplierId);
                if (supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);

                supplier.Status = status;
                await _unitOfWork.TableRepository<TbSupplier>().UpdateAsync(supplier);
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error in ChangeActivationStatusAsync for SupplierId: {supplierId}");
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        public async new Task<IEnumerable<SupplierDto>> GetAllAsync()
        {
            var activeSuppliers = await _unitOfWork.TableRepository<TbSupplier>().GetAsync(a => a.Status == ActivationStatus.Active);
            return _mapper.MapList<TbSupplier, SupplierDto>(activeSuppliers);
        }


        private new async Task<OperationResult> CreateAsync(SupplierDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var supplierEntity = _mapper.MapModel<SupplierDto, TbSupplier>(dto);
                supplierEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.Supplier);
                var supplierResult = await _unitOfWork.TableRepository<TbSupplier>().CreateAsync(supplierEntity);

                //Create the supplier balance record             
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
                else
                    await _supplierBalanceService.CreateInitialBalanceRecordAsync(supplierResult.Id);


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
