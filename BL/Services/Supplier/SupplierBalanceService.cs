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

        public async Task<OperationResult> CreateInitialBalanceRecordAsync(Guid supplierId, decimal openingBalance = 0)
        {
            try
            {
                // ✅ Validation - تحقق إن المورد مش عنده رصيد خالص
                var existing = await _unitOfWork.TableRepository<TbSupplierBalance>()
                    .FindAsync(b => b.SupplierId == supplierId
                                              && b.OrganizationId == _requestContext.OrganizationId);

                if (existing != null)
                    throw new InvalidOperationException(
                        $"المورد لديه رصيد افتتاحي بالفعل");

                // AP Logic (عكس العميل)
                decimal debit = openingBalance < 0 ? Math.Abs(openingBalance) : 0;
                decimal credit = openingBalance > 0 ? openingBalance : 0;

                var supplierBalance = new TbSupplierBalance
                {
                    SupplierId = supplierId,
                    OrganizationId = _requestContext.OrganizationId,
                    OpeningBalance = openingBalance,
                    DebitTotal = debit,
                    CreditTotal = credit,
                    Balance = openingBalance
                };

                await _unitOfWork.TableRepository<TbSupplierBalance>().CreateAsync(supplierBalance);
                await _unitOfWork.CommitAsync();

                _logger.Information($"Supplier balance created successfully. SupplierId: {supplierId}");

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
