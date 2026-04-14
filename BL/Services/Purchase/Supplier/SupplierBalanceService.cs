using BL.Contracts.IMapper;
using BL.Contracts.Services.Purchase.Supplier;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Services.Base;
using Common.Enumerations.ReferenceCodeCounter;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Organization;
using Domains.Entities.Purchase.Supplier;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Purchase.Supplier.Balance;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Purchase.Supplier
{
    public class SupplierBalanceService : BaseService<TbSupplierBalance, SupplierBalanceDto>, ISupplierBalanceService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRequestContextService _requestContext;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public SupplierBalanceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IRequestContextService requestContext,
            IReferenceCodeSequenceService referenceCodeSequenceService)
           : base(unitOfWork.TableRepository<TbSupplierBalance>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _requestContext = requestContext;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        public async Task<OperationResult> CreateInitialBalanceRecordAsync(Guid supplierId, decimal openingBalance = 0)
        {
            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while creating supplier balance for SupplierId: {supplierId}", ex);
                throw;
            }
        }

        //This method uses raw sql to avoid concurrency problem
        public async Task<OperationResult> UpdateSupplierBalanceAsync(TbJournalEntryLine line)
        {
            if (line.SupplierId == null)
                throw new NotFoundException("Error while updating Supplier balances", _logger);

            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating Supplier balances", ex);
                throw;
            }
        }

        public async Task<OperationResult> AdjustSupplierBalanceAsync(AdjustSupplierBalanceDto dto)
        {
            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error adjusting supplier balance", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<SupplierBalanceDto> GetSupplierBalanceAsync(Guid supplierId)
        {
            try
            {
                var balance = await _unitOfWork.TableRepository<TbSupplierBalance>().FindAsync(a => a.SupplierId == supplierId);
                return _mapper.MapModel<TbSupplierBalance, SupplierBalanceDto>(balance);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
                throw;
            }
        }
    }
}
