using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Purchase.Supplier;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Account;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.Accounting.OpeningBalance.Product;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Accounting.OpeningBalance
{
    public class OpeningBalanceService : IOpeningBalanceService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISupplierBalanceService _supplierBalanceService;
        private readonly IJournalEntryService _journalEntryService;
        private readonly ITimeZoneService _timeZoneService; //
        private readonly IRequestContextService _requestContext; // 


        public OpeningBalanceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            ISupplierBalanceService supplierBalanceService,
            IJournalEntryService journalEntryService,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _supplierBalanceService = supplierBalanceService;
            _journalEntryService = journalEntryService;
            _timeZoneService = timeZoneService;
            _requestContext = requestContext;
        }

        public async Task<OperationResult> AddCustomersOpeningBalancesEntryAsync(CustomerOpeningBalancesRequestDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return OperationResult.FailureResult("No Items provided");

            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error adding opening balances", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        public async Task<OperationResult> AddSuppliersOpeningBalancesEntryAsync(SupplierOpeningBalancesRequestDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return OperationResult.FailureResult("No opening balance items provided");

            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error adding suppliers opening balances", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }


        public async Task<OperationResult> AddProductsOpeningBalancesAsync(ProductOpeningBalancesRequestDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return OperationResult.FailureResult("No items provided");

            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error adding products opening balances", ex);
                throw;
            }
        }

        public async Task<OperationResult> AddAccountsOpeningBalancesAsync(AccountOpeningBalancesRequestDto dto)
        {
            if (dto?.Items == null || !dto.Items.Any())
                return OperationResult.FailureResult("No accounts provided");

            try
            {
                // Hidden logic

                return OperationResult.SuccessResult("Opening balances added successfully");
            }
            catch (Exception ex)
            {
                _logger.Error("Error adding accounts opening balances", ex);
                throw;
            }
        }
    }
}
