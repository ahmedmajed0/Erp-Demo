using BL.Contracts.IMapper;
using BL.Contracts.Services.Supplier;
using BL.Services.Base;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Supplier;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Supplier
{
    public class SupplierBalanceService : BaseService<TbSupplierBalance, SupplierBalanceDto>, ISupplierBalanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public SupplierBalanceService(
            IUnitOfWork unitOfWork,
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext)
           : base(unitOfWork.TableRepository<TbSupplierBalance>(), mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
        }

        public async Task<OperationResult> CreateInitialBalanceRecordAsync(Guid supplierId)
        {
            try
            {
                var supplierBalance = new TbSupplierBalance
                {
                    SupplierId = supplierId,
                    OrganizationId = _requestContext.OrganizationId,
                    DebitTotal = 0,
                    CreditTotal =  0,
                    Balance = 0
                };
                await _unitOfWork.TableRepository<TbSupplierBalance>().CreateAsync(supplierBalance);
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating initial Supplier balance", ex);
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
                var updateSql = @"
            UPDATE TbSupplierBalances WITH (UPDLOCK, ROWLOCK)
            SET 
                DebitTotal = DebitTotal + @Debit,
                CreditTotal = CreditTotal + @Credit,
                Balance = Balance + (@Debit - @Credit)
            WHERE SupplierId = @SupplierId and OrganizationId = @OrganizationId;";

                var affectedRows = await _unitOfWork.TableRepository<TbSupplierBalance>()
                    .ExecuteSqlRawAsync(updateSql,
                        new SqlParameter("@SupplierId", line.SupplierId.Value),
                        new SqlParameter("@Debit", line.Debit),
                        new SqlParameter("@Credit", line.Credit),
                        new SqlParameter("@OrganizationId", _requestContext.OrganizationId)
                    );

                // ✅ تحقق إن المورد موجود
                if (affectedRows == 0)
                {
                    throw new NotFoundException(
                        $"Supplier balance not found for SupplierId: {line.SupplierId}",
                        _logger
                    );
                }

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating Supplier balances", ex);
                throw;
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
