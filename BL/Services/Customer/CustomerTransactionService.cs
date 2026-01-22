using BL.Contracts.IMapper;
using BL.Contracts.Services.Customer;
using BL.Services.Base;
using Common.Enumerations.Accounting;
using Common.Enumerations.CommonEntities;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.CommonEntities;
using Domains.Entities.Customer;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Resources;
using Serilog;
using Shared.DTOs.CommonEntities;
using Shared.DTOs.Customer;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Customer
{
    public class CustomerTransactionService : BaseService<TbCustomerTransaction, CustomerTransactionDto>, ICustomerTransactionService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;

        private readonly IUnitOfWork _unitOfWork;

        public CustomerTransactionService(
        ILogger logger,
        IBaseMapper mapper,
        IUnitOfWork unitOfWork)
        : base(unitOfWork.TableRepository<TbCustomerTransaction>(), mapper)
            {
                _logger = logger;
                _mapper = mapper;
                _unitOfWork = unitOfWork;
            }

        public async new Task<OperationResult> CreateAsync(CustomerTransactionDto dto)
        {
            try
            {

                var customer = await _unitOfWork.TableRepository<TbCustomer>()
                    .FindAsyncNoTracking(c => c.Id == dto.CustomerId);

                if (customer == null)
                    return OperationResult.FailureResult("Customer not found");

                // Get or create balance
                var balance = await GetOrCreateBalanceAsync(dto.CustomerId);

                // Calculate amounts
                decimal debit = dto.TransactionType == TransactionType.Debit ? dto.Amount : 0;
                decimal credit = dto.TransactionType == TransactionType.Credit ? dto.Amount : 0;
                decimal newBalance = balance.CurrentBalance + debit - credit;

                // Create transaction
                var transaction = new TbCustomerTransaction
                {
                    OrganizationId = customer.OrganizationId,
                    CustomerId = dto.CustomerId,
                    TransactionDate = DateTime.UtcNow,
                    TransactionType = dto.TransactionType,
                    SourceType = dto.SourceType,
                    SourceId = dto.SourceId,
                    Debit = debit,
                    Credit = credit,
                    BalanceAfter = newBalance,
                    Description = dto.Description
                };

                await _unitOfWork.BeginTransactionAsync();

                await _unitOfWork.TableRepository<TbCustomerTransaction>().CreateAsync(transaction);

                // Update balance
                balance.CurrentBalance = newBalance;
                balance.LastTransactionDate = transaction.TransactionDate;
                await _unitOfWork.TableRepository<TbCustomerBalance>().UpdateAsync(balance);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error adding customer transaction", ex);
                return OperationResult.FailureResult("Error adding transaction");
            }
        }

        public async Task<OperationResult> AddOpeningBalanceAsync(Guid customerId, decimal amount)
        {
            var dto = new CustomerTransactionDto
            {
                CustomerId = customerId,
                Amount = Math.Abs(amount),
                TransactionType = amount >= 0 ? TransactionType.Debit : TransactionType.Credit,
                SourceType = TransactionSourceType.OpeningBalance,
                Description =  "Opening Balance"
            };

            return await CreateAsync(dto);
        }

        public async Task<OperationResult> RecordInvoiceTransactionAsync(Guid invoiceId)
        {
            var invoice = await _unitOfWork.TableRepository<TbSalesInvoice>()
                .FindAsyncNoTracking(i => i.Id == invoiceId);

            if (invoice == null)
                return OperationResult.FailureResult("Invoice not found");

            var dto = new CustomerTransactionDto
            {
                CustomerId = invoice.CustomerId,
                Amount = invoice.NetTotal,
                TransactionType = TransactionType.Debit,
                SourceType = TransactionSourceType.SalesInvoice,
                SourceId = invoiceId,
                TransactionDate = invoice.IssueDate,
                Description = $"Sales Invoice {invoice.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }

        public async Task<OperationResult> RecordReturnTransactionAsync(Guid returnId)
        {
            var salesReturn = await _unitOfWork.TableRepository<TbSalesReturn>()
                .FindAsyncNoTracking(r => r.Id == returnId);

            if (salesReturn == null)
                return OperationResult.FailureResult("Return not found");

            var dto = new CustomerTransactionDto
            {
                CustomerId = salesReturn.CustomerId,
                Amount = salesReturn.NetTotal,
                TransactionType = TransactionType.Credit,
                SourceType = TransactionSourceType.SalesReturn,
                SourceId = returnId,
                TransactionDate = salesReturn.ReturnDate,
                Description = $"Sales Return {salesReturn.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }

        public async Task<OperationResult> RecordPaymentTransactionAsync(Guid paymentVoucherId)
        {
            var payment = await _unitOfWork.TableRepository<TbCustomerPaymentVoucher>()
                .FindAsyncNoTracking(p => p.Id == paymentVoucherId);

            if (payment == null)
                return OperationResult.FailureResult("Payment not found");

            var dto = new CustomerTransactionDto
            {
                CustomerId = payment.CustomerId,
                Amount = payment.TotalAmount,
                TransactionType = TransactionType.Credit,
                SourceType = TransactionSourceType.Payment,
                SourceId = paymentVoucherId,
                TransactionDate = payment.PaymentDate,
                Description = $"Payment {payment.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }

        public async Task<OperationResult> RecordRefundTransactionAsync(Guid paymentVoucherId)
        {
            var payment = await _unitOfWork.TableRepository<TbCustomerPaymentVoucher>()
                .FindAsyncNoTracking(p => p.Id == paymentVoucherId);

            if (payment == null)
                return OperationResult.FailureResult("Refund voucher not found");

            var dto = new CustomerTransactionDto
            {
                CustomerId = payment.CustomerId,
                Amount = payment.TotalAmount,
                TransactionType = TransactionType.Debit, //  Refund
                SourceType = TransactionSourceType.Refund,
                SourceId = paymentVoucherId,
                TransactionDate = payment.PaymentDate,
                Description = $"Refund {payment.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }


        // ===== Helper Method =====
        private async Task<TbCustomerBalance> GetOrCreateBalanceAsync(Guid customerId)
        {
            var balance = await _unitOfWork.TableRepository<TbCustomerBalance>()
                .FindAsync(b => b.CustomerId == customerId);

            if (balance == null)
            {
                balance = new TbCustomerBalance
                {
                    CustomerId = customerId,
                    CurrentBalance = 0,
                    LastTransactionDate = DateTime.UtcNow
                };
                var result = await _unitOfWork.TableRepository<TbCustomerBalance>().CreateAsync(balance);

            }

            return balance;
        }
    }
}
