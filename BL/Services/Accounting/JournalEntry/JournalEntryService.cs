using BL.Contracts.GeneralService.CMS;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Purchase.Supplier;
using BL.Contracts.Services.Sales.Customer;
using BL.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Accounting.JournalEntry;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Accounting.JournalEntry
{
    public class JournalEntryService : BaseService<TbJournalEntry, JournalEntryDto>, IJournalEntryService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ISupplierBalanceService _supplierBalanceService;


        public JournalEntryService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService,
            ISupplierBalanceService supplierBalanceService)
            : base(unitOfWork.TableRepository<TbJournalEntry>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _supplierBalanceService = supplierBalanceService;
        }


        public async Task<OperationResult> JournalEntryHandlerAsync(JournalEntryDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error("Error while subimit InventoryCount", ex);
                return OperationResult.FailureResult(NotifiAndAlertsResources.General_UnexpectedError);
            }
        }

        private async Task<OperationResult> CreateAsync(JournalEntryDto dto, List<IFormFile> attachments)
        {
            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating Sales Invoice", ex);
                throw;
            }
        }

        private async Task<OperationResult> UpdateAsync(JournalEntryDto dto, List<IFormFile> attachments)
        {

            try
            {
                // Hidden logic

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while updating Sales invoice", ex);
                throw;
            }

        }
        public async Task<JournalEntryDto> FindWithDetailsAsync(Guid id)
        {
            var dto = new JournalEntryDto();

            // Hidden logic

            return dto;
        }

        private async Task SyncItems(Guid journalEntryId, List<JournalEntryLineDto> newLines)
        {
            try
            {
                // Hidden logic
            }
            catch (Exception ex)
            {
                _logger.Error("Error while syncing journal entry lines", ex);
                throw;
            }
        }
        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            return $"Hidden logic";
        }
    }
}
