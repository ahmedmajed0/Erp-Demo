using BL.Contracts.IMapper;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Sales.Customer;
using BL.Services.Base;
using Common.Enumerations.ReferenceCodeCounter;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Organization;
using Domains.Entities.Sales.Customer;
using Microsoft.Data.SqlClient;
using Resources;
using Serilog;
using Shared.DTOs.Sales.Customer.Balance;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Sales.Customer
{
    public class CustomerBalanceService : BaseService<TbCustomerBalance, CustomerBalanceDto>, ICustomerBalanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public CustomerBalanceService(
            IUnitOfWork unitOfWork,
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext,
            IReferenceCodeSequenceService referenceCodeSequenceService)
             : base(unitOfWork.TableRepository<TbCustomerBalance>(), mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }

        /// <summary>
        /// Creates a customer balance record with proper accounting logic
        /// </summary>
        /// <param name="customerId">The customer ID</param>
        /// <param name="openingBalance">The opening balance (positive = customer owes us, negative = we owe customer)</param>
        /// <returns>Operation result</returns>
        public async Task<OperationResult> CreateInitialBalanceRecordAsync(Guid customerId, decimal openingBalance = 0)
        {
            try
            {
                // ✅ Validation - تحقق إن العميل مش عنده رصيد خالص
                var existing = await _unitOfWork.TableRepository<TbCustomerBalance>()
                    .FindAsync(b => b.CustomerId == customerId
                                              && b.OrganizationId == _requestContext.OrganizationId);

                if (existing != null)
                    throw new InvalidOperationException(
                        $"العميل لديه رصيد افتتاحي بالفعل");

                decimal debit = openingBalance > 0 ? openingBalance : 0;
                decimal credit = openingBalance < 0 ? Math.Abs(openingBalance) : 0;

                var customerBalance = new TbCustomerBalance
                {
                    CustomerId = customerId,
                    OrganizationId = _requestContext.OrganizationId,
                    OpeningBalance = openingBalance,
                    DebitTotal = debit,
                    CreditTotal = credit,
                    Balance = openingBalance
                };

                await _unitOfWork.TableRepository<TbCustomerBalance>().CreateAsync(customerBalance);
                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error($"Error while creating customer balance for CustomerId: {customerId}", ex);
                throw;
            }
        }


        public async Task<OperationResult> AdjustCustomerBalanceAsync(AdjustCustomerBalanceDto dto)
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

                var customer = await _unitOfWork
                    .TableRepository<TbCustomer>()
                    .FindAsyncNoTracking(a => a.Id == dto.CustomerId);

                if (customer == null)
                    return OperationResult.FailureResult(ErpResources.CustomerNotFound);

                await _unitOfWork.BeginTransactionAsync();

                // ===== Create Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.JournalEntry),
                    EntryDateUtc = DateTime.UtcNow,
                    Description = $"{ErpResources.CustomerBalanceAdjustment} {customer.Name}",
                    CreatedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                var amount = dto.Amount;
                decimal arDebit = amount > 0 ? amount : 0;
                decimal arCredit = amount < 0 ? Math.Abs(amount) : 0;

                var lines = new List<TbJournalEntryLine>
        {
            new TbJournalEntryLine
            {
                JournalEntryId = journalEntry.Id,
                AccountId      = settings.AccountsReceivableId, // AR مش AP
                CustomerId     = dto.CustomerId,
                Debit          = arDebit,
                Credit         = arCredit,
                Notes          = $"{ErpResources.CustomerBalanceAdjustment} {customer.Name}"
            },
            new TbJournalEntryLine
            {
                JournalEntryId = journalEntry.Id,
                AccountId      = settings.OpeningBalanceAccountId,
                Debit          = arCredit,
                Credit         = arDebit,
                Notes          = $"{ErpResources.BalanceAdjustmentCounterEntry}"
            }
        };

                // ===== Validate Balance =====
                var debitSum = lines.Sum(l => l.Debit);
                var creditSum = lines.Sum(l => l.Credit);

                if (debitSum != creditSum)
                    return OperationResult.FailureResult(
                        $"{ErpResources.UnbalancedJournalEntry}. {ErpResources.Debit}={debitSum}, {ErpResources.Credit}={creditSum}");

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                // ===== Update Customer Balance =====
                foreach (var line in lines.Where(l => l.CustomerId == dto.CustomerId))
                {
                    var balanceResult = await UpdateCustomerBalanceAsync(line);
                    if (!balanceResult.Success)
                        throw new InvalidOperationException(
                            $"Failed to update balance for customer {dto.CustomerId}");
                }

                await _unitOfWork.CommitAsync();
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error adjusting customer balance", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        //This method uses raw sql to acoid con currency problem
        public async Task<OperationResult> UpdateCustomerBalanceAsync(TbJournalEntryLine line)
        {
            if (line.CustomerId == null)
                throw new NotFoundException("Error while updating customer balances", _logger);

            try
            {

                var updateSql = @"
                UPDATE TbCustomerBalance WITH (UPDLOCK, ROWLOCK)
                SET 
                    DebitTotal = DebitTotal + @Debit,
                    CreditTotal = CreditTotal + @Credit,
                    Balance = Balance + (@Debit - @Credit)
                WHERE CustomerId = @CustomerId and OrganizationId = @OrganizationId;";

                var affectedRows = await _unitOfWork.TableRepository<TbCustomerBalance>()
                    .ExecuteSqlRawAsync(updateSql,
                        new SqlParameter("@CustomerId", line.CustomerId.Value),
                        new SqlParameter("@Debit", line.Debit),
                        new SqlParameter("@Credit", line.Credit),
                        new SqlParameter("@OrganizationId", _requestContext.OrganizationId)
                    );

                // ✅ Optional: تحقق إن العميل موجود
                if (affectedRows == 0)
                {
                    throw new NotFoundException(
                        $"Customer balance not found for CustomerId: {line.CustomerId}",
                        _logger
                    );
                }

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while updating customer balances", ex);
                throw;
            }
        }

        public async Task<CustomerBalanceDto> GetCustomerBalanceAsync(Guid customerId)
        {
            try
            {
                var balance = await _unitOfWork.TableRepository<TbCustomerBalance>().FindAsync(a => a.CustomerId == customerId);
                return _mapper.MapModel<TbCustomerBalance, CustomerBalanceDto>(balance);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
                throw;
            }
        }
    }
}
