using BL.Contracts.IMapper;
using BL.Contracts.Services.Supplier;
using BL.Services.Base;
using Common.Enumerations.Accounting;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Supplier;
using Domains.Entities.SupplierPaymentVoucher;
using Serilog;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Supplier
{
    /// <summary>
    /// خدمة معاملات الموردين - تعكس معاملات العملاء
    /// الموردين: Credit = دائن (دين علينا), Debit = مدين (سددنا لهم)
    /// </summary>
    public class SupplierTransactionService : BaseService<TbSupplierTransaction, SupplierTransactionDto>, ISupplierTransactionService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public SupplierTransactionService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork)
            : base(unitOfWork.TableRepository<TbSupplierTransaction>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// إنشاء معاملة مورد جديدة
        /// </summary>
        public async new Task<OperationResult> CreateAsync(SupplierTransactionDto dto)
        {
            try
            {
                var supplier = await _unitOfWork.TableRepository<TbSupplier>()
                    .FindAsyncNoTracking(s => s.Id == dto.SupplierId);

                if (supplier == null)
                    return OperationResult.FailureResult("Supplier not found");

                // Get or create balance
                var balance = await GetOrCreateBalanceAsync(dto.SupplierId);

                // Calculate amounts
                // ملاحظة: الموردين عكس العملاء
                // Credit = دين علينا (فاتورة شراء)
                // Debit = سددنا لهم (سداد)
                decimal credit = dto.TransactionType == TransactionType.Credit ? dto.Amount : 0;
                decimal debit = dto.TransactionType == TransactionType.Debit ? dto.Amount : 0;
                decimal newBalance = balance.CurrentBalance + credit - debit;

                // Create transaction
                var transaction = new TbSupplierTransaction
                {
                    OrganizationId = supplier.OrganizationId,
                    SupplierId = dto.SupplierId,
                    TransactionDate =  DateTime.UtcNow,
                    TransactionType = dto.TransactionType,
                    SourceType = dto.SourceType,
                    SourceId = dto.SourceId,
                    Credit = credit,
                    Debit = debit,
                    BalanceAfter = newBalance,
                    Description = dto.Description
                };

                await _unitOfWork.BeginTransactionAsync();

                await _unitOfWork.TableRepository<TbSupplierTransaction>().CreateAsync(transaction);

                // Update balance
                balance.CurrentBalance = newBalance;
                balance.LastTransactionDate = transaction.TransactionDate;
                await _unitOfWork.TableRepository<TbSupplierBalance>().UpdateAsync(balance);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error(ex, "Error adding supplier transaction");
                return OperationResult.FailureResult("Error adding transaction");
            }
        }

        /// <summary>
        /// إضافة رصيد افتتاحي للمورد
        /// Amount موجب = دين علينا (Credit)
        /// Amount سالب = دين لنا (Debit) - نادر جداً
        /// </summary>
        public async Task<OperationResult> AddOpeningBalanceAsync(Guid supplierId, decimal amount)
        {
            var dto = new SupplierTransactionDto
            {
                SupplierId = supplierId,
                Amount = Math.Abs(amount),
                // الموردين عكس العملاء: رصيد موجب = Credit (دين علينا)
                TransactionType = amount >= 0 ? TransactionType.Credit : TransactionType.Debit,
                SourceType = TransactionSourceType.OpeningBalance,
                Description = "Opening Balance"
            };

            return await CreateAsync(dto);
        }

        /// <summary>
        /// تسجيل معاملة فاتورة شراء (Credit - دين علينا)
        /// </summary>
        public async Task<OperationResult> RecordPurchaseInvoiceTransactionAsync(Guid invoiceId)
        {
            var invoice = await _unitOfWork.TableRepository<TbPurchaseInvoice>()
                .FindAsyncNoTracking(i => i.Id == invoiceId);

            if (invoice == null)
                return OperationResult.FailureResult("Purchase invoice not found");

            var dto = new SupplierTransactionDto
            {
                SupplierId = invoice.SupplierId,
                Amount = invoice.NetTotal,
                TransactionType = TransactionType.Credit, // دين علينا للمورد
                SourceType = TransactionSourceType.PurchaseInvoice,
                SourceId = invoiceId,
                TransactionDate = invoice.IssueDate,
                Description = $"Purchase Invoice {invoice.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }

        /// <summary>
        /// تسجيل معاملة مرتجع مشتريات (Debit - تخفيض الدين علينا)
        /// </summary>
        public async Task<OperationResult> RecordPurchaseReturnTransactionAsync(Guid returnId)
        {
            var purchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>()
                .FindAsyncNoTracking(r => r.Id == returnId);

            if (purchaseReturn == null)
                return OperationResult.FailureResult("Purchase return not found");

            var dto = new SupplierTransactionDto
            {
                SupplierId = purchaseReturn.SupplierId,
                Amount = purchaseReturn.NetTotal,
                TransactionType = TransactionType.Debit, // تخفيض الدين علينا
                SourceType = TransactionSourceType.PurchaseReturn,
                SourceId = returnId,
                TransactionDate = purchaseReturn.ReturnDate,
                Description = $"Purchase Return {purchaseReturn.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }

        /// <summary>
        /// تسجيل معاملة سداد للمورد (Debit - سددنا الدين)
        /// </summary>
        public async Task<OperationResult> RecordPaymentTransactionAsync(Guid paymentVoucherId)
        {
            var payment = await _unitOfWork.TableRepository<TbSupplierPaymentVoucher>()
                .FindAsyncNoTracking(p => p.Id == paymentVoucherId);

            if (payment == null)
                return OperationResult.FailureResult("Payment voucher not found");

            var dto = new SupplierTransactionDto
            {
                SupplierId = payment.SupplierId,
                Amount = payment.TotalAmount,
                TransactionType = TransactionType.Debit, // سددنا للمورد
                SourceType = TransactionSourceType.Payment,
                SourceId = paymentVoucherId,
                TransactionDate = payment.PaymentDate,
                Description = $"Payment to Supplier {payment.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }

        /// <summary>
        /// تسجيل معاملة استرداد من المورد (Credit - المورد رد لنا فلوس زيادة)
        /// مثال: سددنا أكتر من اللازم، المورد رد الزيادة
        /// </summary>
        public async Task<OperationResult> RecordRefundTransactionAsync(Guid refundVoucherId)
        {
            var refund = await _unitOfWork.TableRepository<TbSupplierPaymentVoucher>()
                .FindAsyncNoTracking(p => p.Id == refundVoucherId);

            if (refund == null)
                return OperationResult.FailureResult("Refund voucher not found");

            var dto = new SupplierTransactionDto
            {
                SupplierId = refund.SupplierId,
                Amount = refund.TotalAmount,
                TransactionType = TransactionType.Credit, // المورد رد لنا فلوس (نادر)
                SourceType = TransactionSourceType.Refund,
                SourceId = refundVoucherId,
                TransactionDate = refund.PaymentDate,
                Description = $"Refund from Supplier {refund.ReferenceCode}"
            };

            return await CreateAsync(dto);
        }

        // ===== Helper Method =====
        private async Task<TbSupplierBalance> GetOrCreateBalanceAsync(Guid supplierId)
        {
            var balance = await _unitOfWork.TableRepository<TbSupplierBalance>()
                .FindAsync(b => b.SupplierId == supplierId);

            if (balance == null)
            {
                balance = new TbSupplierBalance
                {
                    SupplierId = supplierId,
                    CurrentBalance = 0,
                    LastTransactionDate = DateTime.UtcNow
                };
                await _unitOfWork.TableRepository<TbSupplierBalance>().CreateAsync(balance);
            }

            return balance;
        }
    }
}
