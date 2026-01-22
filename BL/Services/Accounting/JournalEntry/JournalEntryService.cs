using BL.Contracts.GeneralService.CMS;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Supplier;
using BL.Services.Base;
using ClosedXML.Excel;
using Common.Enumerations.Accounting;
using Common.Enumerations.Attachment;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using DAL.Exceptions;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Accounting.OrganizationAccSetting;
using Domains.Entities.Attachment;
using Domains.Entities.Customer;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Supplier;
using Microsoft.AspNetCore.Http;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Attachment;
using Shared.DTOs.Customer;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Accounting.JournalEntry
{
    public class JournalEntryService : BaseService<TbJournalEntry, JournalEntryDto>, IJournalEntryService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentService _attachmentService;
        private readonly IFileUploadService _fileUploadService;
        private readonly ICustomerTransactionService _customerTransactionService;
        private readonly ISupplierTransactionService _supplierTransactionService;


        public JournalEntryService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IAttachmentService attachmentService,
            IFileUploadService fileUploadService,
            ICustomerTransactionService customerTransactionService,
            ISupplierTransactionService supplierTransactionService)
            : base(unitOfWork.TableRepository<TbJournalEntry>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _attachmentService = attachmentService;
            _fileUploadService = fileUploadService;
            _customerTransactionService = customerTransactionService;
            _supplierTransactionService = supplierTransactionService;
        }

        public async Task<OperationResult> AddCustomerOpeningBalanceEntryAsync(CustomerOpeningBalancesRequestDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return OperationResult.FailureResult("No هفثةس provided");

            try
            {
                var settings =( await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().GetAllAsync()).FirstOrDefault();

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                await _unitOfWork.BeginTransactionAsync();

                // ===== إنشاء الـ Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await GenerateNextReferenceCodeAsync(),
                    EntryDate = dto.TransactionDate,
                    Description = dto.Description,
                    CreatedDateUtc = DateTime.UtcNow
                };

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();
                decimal totalDebit = 0;

                var customerIds = dto.Items.Select(b => b.CustomerId).ToList();
                var customers = (await _unitOfWork.TableRepository<TbCustomer>().GetAsync(c => customerIds.Contains(c.Id)))
                                .ToDictionary(c => c.Id);

                // ===== إضافة كل عميل كـ Debit =====
                foreach (var bal in dto.Items)
                {
                    if (bal.Amount <= 0)
                        continue;


                    await _customerTransactionService.AddOpeningBalanceAsync(bal.CustomerId, bal.Amount);

                    var customer = customers[bal.CustomerId];

                    // Entry Line للـ Journal
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = settings.AccountsReceivableId, // حساب العميل (AR)
                        Debit = bal.Amount,
                        Credit = 0,
                        Notes = $"Opening balance for customer {customer.Name} " +
                        $"رصيد افتتاحي للعميل {customer.Name}"
                    });

                    totalDebit += bal.Amount;
                }

                // ===== إضافة Credit إجمالي للحساب الافتتاحي =====
                lines.Add(new TbJournalEntryLine
                {
                    JournalEntryId = journalEntry.Id,
                    AccountId = dto.OpeningBalanceAccountId,
                    Debit = 0,
                    Credit = totalDebit,
                    Notes = "Total opening balances "
                });

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error adding opening balances", ex);
                throw;
            }
        }

        public async Task<OperationResult> AddSupplierOpeningBalanceEntryAsync(SupplierOpeningBalancesRequestDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return OperationResult.FailureResult("No items provided");

            try
            {
                var settings = (await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().GetAllAsync()).FirstOrDefault();
                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                await _unitOfWork.BeginTransactionAsync();

                // ===== إنشاء الـ Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await GenerateNextReferenceCodeAsync(),
                    EntryDate = dto.TransactionDate,
                    Description = dto.Description,
                    CreatedDateUtc = DateTime.UtcNow
                };

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();
                decimal totalCredit = 0; 

                var supplierIds = dto.Items.Select(b => b.SupplierId).ToList();
                var suppliers = (await _unitOfWork.TableRepository<TbSupplier>().GetAsync(s => supplierIds.Contains(s.Id)))
                                .ToDictionary(s => s.Id);

                foreach (var bal in dto.Items)
                {
                    if (bal.Amount <= 0)
                        continue;

                    await _supplierTransactionService.AddOpeningBalanceAsync(bal.SupplierId, bal.Amount);

                    var supplier = suppliers[bal.SupplierId];

                    // Entry Line للـ Journal - المورد Credit في AP
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = settings.AccountsPayableId, 
                        Debit = 0,  
                        Credit = bal.Amount, 
                        Notes = $"Opening balance for supplier {supplier.Name} - " +
                                $"رصيد افتتاحي للمورد {supplier.Name}"
                    });

                    totalCredit += bal.Amount;
                }

                lines.Add(new TbJournalEntryLine
                {
                    JournalEntryId = journalEntry.Id,
                    AccountId = dto.OpeningBalanceAccountId,
                    Debit = totalCredit, 
                    Credit = 0,
                    Notes = "Total suppliers opening balances - إجمالي الأرصدة الافتتاحية للموردين"
                });

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);
                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error adding suppliers opening balances", ex);
                throw;
            }
        }

        public async Task<OperationResult> JournalEntryHandlerAsync(JournalEntryDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            try
            {

                // Validate attachments using the service
                if (attachments != null && attachments.Count > 0)
                {
                    var validation = _fileUploadService.ValidateAttachments(
                        attachments,
                        FileUploadConfig.MaxFiles,
                        (int)FileUploadConfig.MaxFileSizeBytes
                    );

                    if (!validation.isValid)
                    {
                        return OperationResult.FailureResult(validation.errorMessage);
                    }
                }

                // Validate EntryLines if approving
                if (dto.EntryLines?.Any() != true)
                {
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_CannotApproveWithoutItems);
                }

                if (dto.EntryLines.Sum(a => a.Debit) != dto.EntryLines.Sum(a => a.Credit))
                {
                    OperationResult.FailureResult("the balance not equivlant");
                }

                OperationResult result = new OperationResult();

                if (dto.Id == Guid.Empty)
                    result = await CreateAsync(dto, attachments);
                else
                    result = await UpdateAsync(dto, attachments);

                if (!result.Success)
                    return result;

                // Return proper message
                string successMessage = submitAction == SaveActionType.Draft
                    ? ErpResources.SalesInvoice_SavedAsDraft
                    : ErpResources.SalesInvoice_Approved;

                return OperationResult.SuccessResult(successMessage);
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
                await _unitOfWork.BeginTransactionAsync();

                var journalEntity = _mapper.MapModel<JournalEntryDto, TbJournalEntry>(dto);
                journalEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();


                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntity);

                if (dto.EntryLines != null && dto.EntryLines.Any())
                {
                    foreach (var line in dto.EntryLines)
                    {
                        line.JournalEntryId = result.Id;
                    }

                    var linesEntities = _mapper.MapList<JournalEntryLineDto, TbJournalEntryLine>(dto.EntryLines);
                    await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(linesEntities);

                }

                await _unitOfWork.CommitAsync();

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
                // first check if he try to update approved Pi
                var oldjournalEntry = await _unitOfWork.TableRepository<TbJournalEntry>().FindAsyncNoTracking(a => a.Id == dto.Id);

                if (oldjournalEntry == null)
                    return OperationResult.FailureResult(ErpResources.SalesInvoice_NotFound);


                await _unitOfWork.BeginTransactionAsync();

                var entity = _mapper.MapModel<JournalEntryDto, TbJournalEntry>(dto);

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().UpdateAsync(entity);

                await SyncItems(result.Id, dto.EntryLines);

                await _unitOfWork.CommitAsync();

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

            var journalEntry = await _unitOfWork.Repository<TbJournalEntry>().FindAsync(a => a.Id == id);

            if (journalEntry == null)
                throw new NotFoundException("Sales journal Entry not found.", _logger);

            dto = _mapper.MapModel<TbJournalEntry, JournalEntryDto>(journalEntry);

            var lines = await _unitOfWork.Repository<TbJournalEntryLine>()
                .GetAsync(a => a.JournalEntryId == id);
            dto.EntryLines = _mapper.MapList<TbJournalEntryLine, JournalEntryLineDto>(lines).ToList();

            //var attachments = await _unitOfWork.Repository<TbAttachment>()
            //    .GetAsync(a => a.ReferenceId == id);

            //dto.Attachments = _mapper.MapList<TbAttachment, AttachmentDto>(attachments).ToList();

            return dto;
        }

        private async Task SyncItems(Guid journalEntryId, List<JournalEntryLineDto> newLines)
        {
            try
            {
                var repo = _unitOfWork.TableRepository<TbJournalEntryLine>();

                // Get existing items
                var oldLines = (await repo.GetAsync(x => x.JournalEntryId == journalEntryId)).ToList();

                // Insert new items
                var newOnes = newLines.Where(x => x.Id == Guid.Empty).ToList();
                foreach (var line in newOnes)
                {
                    line.JournalEntryId = journalEntryId;
                    var entity = _mapper.MapModel<JournalEntryLineDto, TbJournalEntryLine>(line);
                    await repo.CreateAsync(entity);
                }

                // Update edited items
                var updatedOnes = newLines.Where(x => x.Id != Guid.Empty).ToList();
                foreach (var line in updatedOnes)
                {
                    var entity = _mapper.MapModel<JournalEntryLineDto, TbJournalEntryLine>(line);
                    await repo.UpdateAsync(entity);
                }

                // Delete removed items
                var deletedOnes = oldLines
                    .Where(x => !newLines.Any(n => n.Id == x.Id))
                    .ToList();

                foreach (var del in deletedOnes)
                    await repo.HardDeleteAsync(del.Id);
            }
            catch (Exception ex)
            {
                _logger.Error("Error while syncing journal entry lines", ex);
                throw;
            }
        }
        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = $"{ReferenceCodePrefixes.JournalEntry}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbJournalEntry>()
                .GetAsync(a => a.ReferenceCode.StartsWith(prefix)))
                .OrderByDescending(t => t.CreatedDateUtc)
                .FirstOrDefault();

            int nextNumber = 1;
            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
            {
                var parts = existing.ReferenceCode.Split(ReferenceCodePrefixes.Separator);
                if (parts.Length >= 2 && int.TryParse(parts.Last(), out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"{ReferenceCodePrefixes.JournalEntry}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }
    }
}
