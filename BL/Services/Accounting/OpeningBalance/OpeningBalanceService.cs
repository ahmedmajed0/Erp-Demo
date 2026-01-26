using BL.Contracts.GeneralService.CMS;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Supplier;
using Common.Enumerations.Accounting;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Accounting.OrganizationAccSetting;
using Domains.Entities.Customer;
using Domains.Entities.Product;
using Domains.Entities.Supplier;
using Domains.Entities.Warehouse;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Account;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.Accounting.OpeningBalance.Product;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Accounting.OpeningBalance
{
    public class OpeningBalanceService : IOpeningBalanceService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryTransactionService _inventoryTransactionService;
        private readonly ICustomerBalanceService _customerBalanceService;
        private readonly ISupplierBalanceService _supplierBalanceService;
        private readonly IJournalEntryService _journalEntryService;


        public OpeningBalanceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IInventoryTransactionService inventoryTransactionService,
            ICustomerBalanceService customerBalanceService,
            ISupplierBalanceService supplierBalanceService,
            IJournalEntryService journalEntryService)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _inventoryTransactionService = inventoryTransactionService;
            _customerBalanceService = customerBalanceService;
            _supplierBalanceService = supplierBalanceService;
            _journalEntryService = journalEntryService;
        }

        public async Task<OperationResult> AddCustomersOpeningBalancesEntryAsync(CustomerOpeningBalancesRequestDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return OperationResult.FailureResult("No هفثةس provided");

            try
            {
                var settings = (await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().GetAllAsync()).FirstOrDefault();

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                await _unitOfWork.BeginTransactionAsync();

                // ===== إنشاء الـ Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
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

                    var customer = customers[bal.CustomerId];

                    // Entry Line للـ Journal

                    var line = new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = settings.AccountsReceivableId, // حساب العميل (AR)
                        CustomerId = bal.CustomerId,
                        Debit = bal.Amount,
                        Credit = 0,
                        Notes = $"Opening balance for customer {customer.Name} " +
                        $"رصيد افتتاحي للعميل {customer.Name}"
                    };


                    lines.Add(line);

                    await _customerBalanceService.UpdateCustomerBalance(line);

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

        public async Task<OperationResult> AddSuppliersOpeningBalancesEntryAsync(SupplierOpeningBalancesRequestDto dto)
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
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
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

                    var supplier = suppliers[bal.SupplierId];

                    // Entry Line للـ Journal - المورد Credit في AP

                    var line = new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = settings.AccountsPayableId,
                        SupplierId = supplier.Id,
                        Debit = 0,
                        Credit = bal.Amount,
                        Notes = $"Opening balance for supplier {supplier.Name} - " +
                                $"رصيد افتتاحي للمورد {supplier.Name}"
                    };

                    lines.Add(line);
                    await _supplierBalanceService.UpdateSupplierBalanceAsync(line);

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

        public async Task<OperationResult> AddProductsOpeningBalancesAsync(ProductOpeningBalancesRequestDto dto)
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
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    EntryDate = dto.TransactionDate,
                    Description = dto.Description,
                    CreatedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();
                decimal totalInventoryValue = 0;

                // جلب الـ Warehouses و Products دفعة واحدة
                var warehouseIds = dto.Items.Select(i => i.WarehouseId).Distinct().ToList();
                var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();

                var warehouses = (await _unitOfWork.TableRepository<TbWarehouse>()
                    .GetAsync(w => warehouseIds.Contains(w.Id)))
                    .ToDictionary(w => w.Id);

                var products = (await _unitOfWork.TableRepository<TbProduct>()
                    .GetAsync(p => productIds.Contains(p.Id)))
                    .ToDictionary(p => p.Id);

                // ===== معالجة كل منتج =====
                foreach (var item in dto.Items)
                {
                    if (item.Amount <= 0 || item.UnitCost <= 0)
                        continue;

                    // التحقق من وجود المخزن والمنتج
                    if (!warehouses.TryGetValue(item.WarehouseId, out var warehouse))
                        return OperationResult.FailureResult($"Warehouse not found");

                    if (!products.TryGetValue(item.ProductId, out var product))
                        return OperationResult.FailureResult($"Product  not found");


                    decimal itemTotalValue = item.Amount * item.UnitCost;

                    // إضافة الرصيد الافتتاحي للمخزون
                    var transactionResult = await _inventoryTransactionService.AddOpeningBalanceTransactionAsync(
                        item.ProductId,
                        item.WarehouseId,
                        item.Amount,
                        item.UnitCost
                    );

                    if (!transactionResult.Success)
                    {
                        _unitOfWork.Rollback();
                        return transactionResult; // أو OperationResult.FailureResult(inventoryResult.Message)
                    }

                    // Entry Line - Debit حساب المخزن (Inventory Asset)
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = warehouse.AccountId, // حساب المخزن من شجرة الحسابات
                        Debit = itemTotalValue,
                        Credit = 0,
                        Notes = $"Opening balance for product '{product.Title}' in warehouse '{warehouse.NameEn}' - " +
                                $"Qty: {item.Amount}, Cost: {item.UnitCost} - " +
                                $"رصيد افتتاحي للمنتج '{product.Title}' في مخزن '{warehouse.NameAr}'"
                    });

                    totalInventoryValue += itemTotalValue;
                }

                // ===== Credit إجمالي قيمة المخزون في حساب الأرصدة الافتتاحية =====
                lines.Add(new TbJournalEntryLine
                {
                    JournalEntryId = journalEntry.Id,
                    AccountId = dto.OpeningBalanceAccountId,
                    Debit = 0,
                    Credit = totalInventoryValue,
                    Notes = $"Total inventory opening balances - إجمالي الأرصدة الافتتاحية للمخزون - Total Value: {totalInventoryValue:N2}"
                });

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);


                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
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
                var settings = (await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>()
                    .GetAllAsync()).FirstOrDefault();

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                await _unitOfWork.BeginTransactionAsync();

                // ===== إنشاء الـ Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    EntryDate = dto.TransactionDate,
                    Description = dto.Description,
                    ReferenceType = JournalReferenceType.OpeningBalance,
                };

                await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();

                // ===== جلب معلومات الحسابات =====
                var accountIds = dto.Items.Select(b => b.AccountId).ToList();
                var accounts = (await _unitOfWork.TableRepository<TbChartOfAccount>()
                    .GetAsync(c => accountIds.Contains(c.Id)))
                    .ToDictionary(c => c.Id);

                decimal totalDebit = 0;
                decimal totalCredit = 0;

                // ===== إضافة كل حساب حسب طبيعته =====
                foreach (var bal in dto.Items)
                {
                    if (bal.Amount <= 0)
                        continue;

                    if (!accounts.TryGetValue(bal.AccountId, out var account))
                    {
                        _logger.Warning($"Account {bal.AccountId} not found, skipping");
                        continue;
                    }

                    // ✅ تحديد Debit/Credit حسب طبيعة الحساب
                    bool isDebitNature = account.AccountNature == AccountNature.Debit;

                    var line = new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = account.Id,
                        Debit = isDebitNature ? bal.Amount : 0,
                        Credit = isDebitNature ? 0 : bal.Amount,
                        Notes = $"Opening balance for {account.NameEn} - رصيد افتتاحي لـ {account.NameAr}"
                    };

                    lines.Add(line);

                    if (isDebitNature)
                        totalDebit += bal.Amount;
                    else
                        totalCredit += bal.Amount;
                }

                // ===== إضافة الطرف المقابل (حساب الأرصدة الافتتاحية) =====
                if (totalDebit > totalCredit)
                {
                    // الفرق يكون Credit في حساب الأرصدة الافتتاحية
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = dto.OpeningBalanceEquityAccountId,
                        Debit = 0,
                        Credit = totalDebit - totalCredit,
                        Notes = "Opening balances equity - رأس المال الافتتاحي"
                    });
                }
                else if (totalCredit > totalDebit)
                {
                    // الفرق يكون Debit في حساب الأرصدة الافتتاحية
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = dto.OpeningBalanceEquityAccountId,
                        Debit = totalCredit - totalDebit,
                        Credit = 0,
                        Notes = "Opening balances equity - رأس المال الافتتاحي"
                    });
                }

                // ✅ تحقق من توازن القيد
                var finalDebit = lines.Sum(l => l.Debit);
                var finalCredit = lines.Sum(l => l.Credit);

                if (Math.Abs(finalDebit - finalCredit) > 0.01m)
                {
                    return OperationResult.FailureResult(
                        $"Unbalanced journal entry. Debit: {finalDebit}, Credit: {finalCredit}"
                    );
                }

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);
                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult("Opening balances added successfully");
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error adding accounts opening balances", ex);
                throw;
            }
        }
    }
}
