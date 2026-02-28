using BL.Contracts.IMapper;
using BL.Contracts.Services.Customer;
using BL.Services.Base;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Customer;
using Microsoft.Data.SqlClient;
using Serilog;
using Shared.DTOs.Customer;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Customer
{
    public class CustomerBalanceService : BaseService<TbCustomerBalance, CustomerBalanceDto>, ICustomerBalanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBaseMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRequestContextService _requestContext;

        public CustomerBalanceService(
            IUnitOfWork unitOfWork,
            IBaseMapper mapper,
            ILogger logger,
            IRequestContextService requestContext)
             : base(unitOfWork.TableRepository<TbCustomerBalance>(), mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _requestContext = requestContext;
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

        //This method uses raw sql to acoid con currency problem
        public async Task<OperationResult> UpdateCustomerBalance(TbJournalEntryLine line)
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
