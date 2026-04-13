using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Purchase.Supplier;
using BL.Contracts.Services.Sales.Customer;
using Common.Enumerations.Accounting;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Sales.Customer;
using Domains.Entities.Warehouse;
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
        private readonly IInventoryTransactionService _inventoryTransactionService;
        private readonly ICustomerBalanceService _customerBalanceService;
        private readonly ISupplierBalanceService _supplierBalanceService;
        private readonly IJournalEntryService _journalEntryService;
        private readonly ITimeZoneService _timeZoneService; //
        private readonly IRequestContextService _requestContext; // 


        public OpeningBalanceService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IInventoryTransactionService inventoryTransactionService,
            ICustomerBalanceService customerBalanceService,
            ISupplierBalanceService supplierBalanceService,
            IJournalEntryService journalEntryService,
            ITimeZoneService timeZoneService,
            IRequestContextService requestContext)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _inventoryTransactionService = inventoryTransactionService;
            _customerBalanceService = customerBalanceService;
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
                var settings = (await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().GetAllAsync()).FirstOrDefault();

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                // Try to get the opening balance account ID
                var openingBalanceAccountId = dto.OpeningBalanceAccountId != Guid.Empty
                    ? dto.OpeningBalanceAccountId
                    : settings.OpeningBalanceAccountId;

                // Validate account exists
                if (openingBalanceAccountId == Guid.Empty)
                {

                    _logger.Error("Opening balance account is not configured in settings");
                    throw new InvalidOperationException(
                        "حساب الرصيد الافتتاحي غير محدد في إعدادات النظام. " +
                        "يرجى تحديد حساب الرصيد الافتتاحي من الإعدادات قبل إنشاء عملاء برصيد افتتاحي."
                    );
                }

                await _unitOfWork.BeginTransactionAsync();

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                // ===== إنشاء الـ Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    EntryDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.TransactionDate, orgTimeZone),
                    Description = dto.Description,
                    ReferenceType = JournalReferenceType.OpeningBalance,
                    CreatedDateUtc = DateTime.UtcNow
                };

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();
                decimal totalDebit = 0;
                decimal totalCredit = 0;

                var customerIds = dto.Items.Select(b => b.CustomerId).ToList();
                var customers = (await _unitOfWork.TableRepository<TbCustomer>().GetAsync(c => customerIds.Contains(c.Id)))
                                .ToDictionary(c => c.Id);

                // ===== إضافة كل عميل كـ Debit =====
                foreach (var item in dto.Items)
                {
                    if (item.Amount == 0)
                        continue;

                    if (!customers.TryGetValue(item.CustomerId, out var customer))
                        throw new InvalidOperationException(
                            $"Customer not found: {item.CustomerId}");

                    decimal debit = 0;
                    decimal credit = 0;

                    if (item.Amount > 0)
                    {
                        debit = item.Amount;
                        totalDebit += item.Amount;
                    }
                    else
                    {
                        credit = Math.Abs(item.Amount);
                        totalCredit += Math.Abs(item.Amount);
                    }
 
                    // Entry Line للـ Journal
                    var line = new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = settings.AccountsReceivableId, // حساب العميل (AR)
                        CustomerId = item.CustomerId,
                        Debit = debit,
                        Credit = credit,
                        Notes = item.Amount > 0
                        ?
                        $"Opening debit  balance for customer {customer.Name} " +
                        $"رصيد افتتاحي للعميل {customer.Name}" 
                        :
                        $"Opening credit   balance for customer {customer.Name} " +
                        $"رصيد افتتاحي للعميل {customer.Name}"
                    };


                    lines.Add(line);


                    //var balanceResult =await _customerBalanceService.UpdateCustomerBalance(line);
                    //if (!balanceResult.Success)
                    //    throw new InvalidOperationException(
                    //        $"Failed to update balance for customer {customer.Id}");


                    var balanceResult = await _customerBalanceService.CreateInitialBalanceRecordAsync(
                            item.CustomerId,
                            item.Amount
                        );

                    if (!balanceResult.Success)
                        throw new InvalidOperationException(
                            $"Failed to create opening balance for customer {customer.Id}");



                    //totalDebit += item.Amount;
                }

                // ===== إضافة Credit إجمالي للحساب الافتتاحي =====

                // ===== Counter Entry (Opening Balance Account) =====
                if (totalDebit > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = openingBalanceAccountId,
                        Debit = 0,
                        Credit = totalDebit,
                        Notes = "Opening balances - debit customers"
                    });
                }

                if (totalCredit > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = openingBalanceAccountId,
                        Debit = totalCredit,
                        Credit = 0,
                        Notes = "Opening balances - credit customers"
                    });
                }

                // ===== Validation =====
                var debitSum = lines.Sum(l => l.Debit);
                var creditSum = lines.Sum(l => l.Credit);

                if (debitSum != creditSum)
                    throw new InvalidOperationException(
                        $"Unbalanced journal entry. Debit={debitSum}, Credit={creditSum}");

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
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
                // ===== Load Accounting Settings =====
                var settings = (await _unitOfWork
                    .TableRepository<TbOrganizationAccountingSetting>()
                    .GetAllAsync())
                    .FirstOrDefault();

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                // ===== Resolve Opening Balance Account =====
                var openingBalanceAccountId = dto.OpeningBalanceAccountId != Guid.Empty
                    ? dto.OpeningBalanceAccountId
                    : settings.OpeningBalanceAccountId;

                if (openingBalanceAccountId == Guid.Empty)
                    return OperationResult.FailureResult(
                        "Opening balance account is not configured");

                await _unitOfWork.BeginTransactionAsync();

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                // ===== Create Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    EntryDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.TransactionDate, orgTimeZone),
                    Description = dto.Description ?? "Supplier Opening Balance",
                    CreatedDateUtc = DateTime.UtcNow
                };

                await _unitOfWork
                    .TableRepository<TbJournalEntry>()
                    .CreateAsync(journalEntry);

                var lines = new List<TbJournalEntryLine>();
                decimal totalDebit = 0;
                decimal totalCredit = 0;

                // ===== Load Suppliers =====
                var supplierIds = dto.Items
                    .Select(i => i.SupplierId)
                    .Distinct()
                    .ToList();

                var suppliers = (await _unitOfWork
                    .TableRepository<TbSupplier>()
                    .GetAsync(s => supplierIds.Contains(s.Id)))
                    .ToDictionary(s => s.Id);

                // ===== Supplier Opening Balance Lines =====
                foreach (var item in dto.Items)
                {
                    if (item.Amount == 0)
                        continue;

                    if (!suppliers.TryGetValue(item.SupplierId, out var supplier))
                        throw new InvalidOperationException(
                            $"Supplier not found: {item.SupplierId}");

                    decimal debit = 0;
                    decimal credit = 0;

                    // AP Logic (inverse of customer)
                    if (item.Amount > 0)
                    {
                        credit = item.Amount;       // We owe supplier
                        totalCredit += item.Amount;
                    }
                    else
                    {
                        debit = Math.Abs(item.Amount); // Supplier owes us
                        totalDebit += Math.Abs(item.Amount);
                    }

                    var line = new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = settings.AccountsPayableId,
                        SupplierId = supplier.Id,
                        Debit = debit,
                        Credit = credit,
                        Notes = item.Amount > 0
                            ? $"Opening credit balance for supplier {supplier.Name}"
                            : $"Opening debit balance for supplier {supplier.Name}"
                    };

                    lines.Add(line);

                    //var balanceResult =
                    //    await _supplierBalanceService.UpdateSupplierBalanceAsync(line);

                    //if (!balanceResult.Success)
                    //    throw new InvalidOperationException(
                    //        $"Failed to update balance for supplier {supplier.Id}");

                    var balanceResult = await _supplierBalanceService.CreateInitialBalanceRecordAsync(
                            item.SupplierId,
                            item.Amount
                        );

                    if (!balanceResult.Success)
                        throw new InvalidOperationException(
                            $"Failed to create opening balance for supplier {supplier.Id}");
                }

                // ===== Counter Entry (Opening Balance Account) =====
                if (totalCredit > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = openingBalanceAccountId,
                        Debit = totalCredit,
                        Credit = 0,
                        Notes = "Opening balances - credit suppliers"
                    });
                }

                if (totalDebit > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = journalEntry.Id,
                        AccountId = openingBalanceAccountId,
                        Debit = 0,
                        Credit = totalDebit,
                        Notes = "Opening balances - debit suppliers"
                    });
                }

                // ===== Validate Journal Entry Balance =====
                var debitSum = lines.Sum(l => l.Debit);
                var creditSum = lines.Sum(l => l.Credit);

                if (debitSum != creditSum)
                    throw new InvalidOperationException(
                        $"Unbalanced journal entry. Debit={debitSum}, Credit={creditSum}");

                // ===== Persist Lines =====
                await _unitOfWork
                    .TableRepository<TbJournalEntryLine>()
                    .AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error adding suppliers opening balances", ex);
                return OperationResult.FailureResult(
                    NotifiAndAlertsResources.General_UnexpectedError);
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

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                // ===== إنشاء الـ Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    EntryDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.TransactionDate, orgTimeZone),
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

                var orgTimeZone = await _timeZoneService.GetOrganizationTimeZoneAsync(_requestContext.OrganizationId);

                // ===== إنشاء الـ Journal Entry =====
                var journalEntry = new TbJournalEntry
                {
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    EntryDateUtc = TimeZoneInfo.ConvertTimeToUtc(dto.TransactionDate, orgTimeZone),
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
