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
                // Validation - Verify that the supplier has no balance at all.
                var existing = await _unitOfWork.TableRepository<TbSupplierBalance>()
                    .FindAsync(b => b.SupplierId == supplierId
                                              && b.OrganizationId == _requestContext.OrganizationId);

                if (existing != null)
                    return OperationResult.FailureResult(ErpResources.SupplierAlreadyHasOpeningBalance);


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
                            Balance = Balance + (@Credit - @Debit)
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

        public async Task<OperationResult> AdjustSupplierBalanceAsync(AdjustSupplierBalanceDto dto)
        {
            try
            {
                if (dto.Amount == 0)
                    return OperationResult.FailureResult(ErpResources.AmountMustBeGreaterThanZero);

                var settings = (await _unitOfWork
                    .TableRepository<TbOrganizationAccountingSetting>()
                    .GetAllAsync())
                    .FirstOrDefault();

                if (settings == null)
                    return OperationResult.FailureResult(ErpResources.AccountingSettingsNotConfigured);

                var supplier = await _unitOfWork
                    .TableRepository<TbSupplier>()
                    .FindAsyncNoTracking(a => a.Id == dto.SupplierId);

                if (supplier == null)
                    return OperationResult.FailureResult(ErpResources.SupplierNotFound);


                await _unitOfWork.BeginTransactionAsync();

                // ===== Create Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.JournalEntry),
                    EntryDateUtc = DateTime.UtcNow,
                    Description = $"{ErpResources.SupplierBalanceAdjustment} {supplier.Name}",
                    CreatedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                var amount = dto.Amount;
                decimal apDebit = amount < 0 ? Math.Abs(amount) : 0;
                decimal apCredit = amount > 0 ? amount : 0;

                var lines = new List<TbJournalEntryLine>
                {
                    new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId      = settings.AccountsPayableId,
                        SupplierId     = dto.SupplierId,
                        Debit          = apDebit,
                        Credit         = apCredit,
                        Notes          = $"{ErpResources.SupplierBalanceAdjustment} {supplier.Name}"
                    },
                    new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId      = settings.OpeningBalanceAccountId,
                        Debit          = apCredit,
                        Credit         = apDebit,
                        Notes          = $"{ErpResources.BalanceAdjustmentCounterEntry}"
                    }
                };

                // ===== Validate Balance =====
                var debitSum = lines.Sum(l => l.Debit);
                var creditSum = lines.Sum(l => l.Credit);

                if (debitSum != creditSum)
                    return OperationResult.FailureResult($"{ErpResources.UnbalancedJournalEntry}. {ErpResources.Debit}={debitSum}, {ErpResources.Credit}={creditSum}");

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                // ===== Update Supplier Balance =====
                foreach (var line in lines.Where(l => l.SupplierId == dto.SupplierId))
                {
                    var balanceResult = await UpdateSupplierBalanceAsync(line);
                    if (!balanceResult.Success)
                        throw new InvalidOperationException(
                            $"Failed to update balance for supplier {dto.SupplierId}");
                }

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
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
