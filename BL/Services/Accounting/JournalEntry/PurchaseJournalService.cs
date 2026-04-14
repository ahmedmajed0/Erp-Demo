using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Purchase.Supplier;
using DAL.Contracts.UnitOfWork;
using Resources;
using Serilog;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Accounting.JournalEntry
{
    public class PurchaseJournalService : IPurchaseJournalService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntryService _journalEntryService;
        private readonly ISupplierBalanceService _supplierBalanceService;



        public PurchaseJournalService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IJournalEntryService journalEntryService,
            ISupplierBalanceService supplierBalanceService)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _journalEntryService = journalEntryService;
            _supplierBalanceService = supplierBalanceService;
        }

        public async Task<OperationResult> CreatePurchaseInvoiceEntryAsync(Guid invoiceId)
        {
            try
            {
                // Hidden logic


                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating purchase invoice journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        public async Task<OperationResult> CreatePurchaseReturnEntryAsync(Guid purchaseReturnId)
        {
            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating purchase return journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        public async Task<OperationResult> CreateSupplierPaymentEntryAsync(Guid paymentVoucherId)
        {
            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {

                _logger.Error("Error while creating supplier payment journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        public async Task<OperationResult> CreateRefundFromSupplierEntryAsync(Guid paymentVoucherId)
        {
            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while creating supplier refund journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }
    }
}
