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

        #region CRUD Functions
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

        #endregion


        #region Views Functions
        public async Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto criteriaModel)
        {
            try
            {
                if (criteriaModel == null)
                    throw new ArgumentNullException(nameof(criteriaModel));

                if (criteriaModel.PageNumber < 1)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageNumber), ValidationResources.PageNumberGreaterThanZero);

                if (criteriaModel.PageSize < 1 || criteriaModel.PageSize > 100)
                    throw new ArgumentOutOfRangeException(nameof(criteriaModel.PageSize), ValidationResources.PageSizeRange);

                var searchModel = criteriaModel as SupplierSearchDto;

                Expression<Func<VwSupplierWithBalance, bool>> filter = x => x.IsDeleted == false;

                if (searchModel != null)
                {
                    if (!string.IsNullOrWhiteSpace(searchModel.Name))
                    {
                        var name = searchModel.Name.Trim().ToLower();
                        filter = filter.And(x =>
                            x.Name != null && x.Name.ToLower().Contains(name));
                    }

                    if (!string.IsNullOrWhiteSpace(searchModel.ReferenceCode))
                    {
                        var referenceCode = searchModel.ReferenceCode.Trim().ToLower();
                        filter = filter.And(x =>
                            x.ReferenceCode != null && x.ReferenceCode.ToLower().Contains(referenceCode));
                    }
                }

                var result = await _unitOfWork.Repository<VwSupplierWithBalance>().GetPageAsync(
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize,
                    filter,
                    orderBy: q => q.OrderByDescending(x => x.CreatedDateUtc));

                var dtos = _mapper.MapList<VwSupplierWithBalance, VwSupplierWithBalanceDto>(result.Items);

                return new PaginatedDataModel<VwSupplierWithBalanceDto>(
                    dtos,
                    result.TotalRecords,
                    criteriaModel.PageNumber,
                    criteriaModel.PageSize);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "An error occurred while getting paginated suppliers with balances.");
                throw;
            }
        }

        public async Task<VwSupplierWithBalanceDto> GetSupplierWithBalanceByIdAsync(Guid supplierId)
        {
            if (supplierId == Guid.Empty)
                throw new ArgumentException("Invalid SupplierId", nameof(supplierId));

            var entity = await _unitOfWork.Repository<VwSupplierWithBalance>().FindAsync(x => x.Id == supplierId && x.IsDeleted == false);
            if (entity == null)
            {
                throw new KeyNotFoundException("Supplier Not Found");
            }
            var dto = _mapper.MapModel<VwSupplierWithBalance, VwSupplierWithBalanceDto>(entity);
            return dto;
        }
        #endregion


        #region Procedures Functions
        public async Task<SpSupplierFinancialSummaryDto> GetFinancialSummaryAsync(Guid supplierId)
        {
            try
            {
                // Build parameters list
                var parameters = new List<SqlParameter>
            {
                new SqlParameter("@OrganizationId", SqlDbType.UniqueIdentifier) { Value = _requestContextService.OrganizationId },
                new SqlParameter("@SupplierId ", SqlDbType.UniqueIdentifier) { Value = supplierId }
            };

                // Execute stored procedure
                var entity = (await _unitOfWork.Repository<SpSupplierFinancialSummary>().ExecuteStoredProcedureAsync(
                    storedProcedureName: "SpSupplierFinancialSummary",
                    parameters: parameters.ToArray()
                )).FirstOrDefault();

                var dto = _mapper.MapModel<SpSupplierFinancialSummary, SpSupplierFinancialSummaryDto>(entity);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in FindByCustomerIdAsync for SupplierId: ", supplierId);
                throw new ApplicationException("An error occurred while retrieving supplier financial summary.", ex);
            }

        }
        #endregion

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
