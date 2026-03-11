using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Services.Base;
using ClosedXML.Excel;
using Common.Enumerations.Accounting;
using Common.Extensions;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Organization;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.ChartOfAccount;

namespace BL.Services.Accounting.ChartOfAccount
{
    public class ChartOfAccountService : BaseService<TbChartOfAccount, ChartOfAccountDto>, IChartOfAccountService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVwChartOfAccountService _vwChartOfAccountService;


        public ChartOfAccountService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IVwChartOfAccountService vwChartOfAccountService)
            : base(unitOfWork.TableRepository<TbChartOfAccount>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _vwChartOfAccountService = vwChartOfAccountService;
        }

        public async Task<bool> ArchieveAsync(Guid accountId)
        {
            // Validate input
            if (accountId == Guid.Empty) throw new ArgumentNullException(nameof(accountId));
            try
            {
                var account = await _unitOfWork.TableRepository<TbChartOfAccount>().FindByIdAsync(accountId);
                account.AccountStatus = AccountStatus.Archived;
                var result = await _unitOfWork.TableRepository<TbChartOfAccount>().SaveAsync(account);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.ChartOfAccounts), ex);
            }
        }

        public new async Task<IEnumerable<ChartOfAccountDto>> GetAllAsync()
        {
            try
            {
                var entities = (await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.AccountStatus == AccountStatus.Active)).OrderBy(a => a.CreatedDateUtc);
                return _mapper.MapList<TbChartOfAccount, ChartOfAccountDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.GetEntitiesError, ErpResources.ChartOfAccounts), ex);
            }
        }
        public async Task<IEnumerable<ChartOfAccountDto>> GetTaxesAccountsAsync()
        {
            try
            {
                var entities = await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.AccountStatus == AccountStatus.Active && (x.AccountType == AccountType.OutputTax || x.AccountType == AccountType.InputTax));
                return _mapper.MapList<TbChartOfAccount, ChartOfAccountDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.GetEntitiesError, ErpResources.ChartOfAccounts), ex);
            }
        }

        public async Task<IEnumerable<ChartOfAccountDto>> GetArchiveHistoryAsync()
        {
            try
            {
                var entities = (await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.AccountStatus == AccountStatus.Archived)).OrderBy(a => a.CreatedDateUtc);
                return _mapper.MapList<TbChartOfAccount, ChartOfAccountDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.GetEntitiesError, ErpResources.ChartOfAccounts), ex);
            }
        }

        public async Task<IEnumerable<ChartOfAccountDto>> SearchAsync(ChartOfAccountSearchDto searchDto)
        {
            try
            {
                var entities = (await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.AccountStatus == AccountStatus.Active &&
                (x.NameAr != null && x.NameAr.ToLower().Contains(searchDto.AccountName) || x.NameEn != null && x.NameEn.ToLower().Contains(searchDto.AccountName) ||
                x.Code != null && x.Code.ToLower().Contains(searchDto.Code) ||
                x.AccountCategory != null && x.AccountCategory == searchDto.AccountCategory ||
                x.AccountNature != null && x.AccountNature == searchDto.AccountNature)))
                    .OrderBy(a => a.CreatedDateUtc);
                return _mapper.MapList<TbChartOfAccount, ChartOfAccountDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.GetEntitiesError, ErpResources.ChartOfAccounts), ex);
            }
        }

        // New method to generate next account code
        public async Task<string> GetNextAccountCodeAsync(Guid? parentId)
        {
            try
            {
                if (parentId == null || parentId == Guid.Empty)
                {
                    // For root accounts, find the highest code and add 1
                    var rootAccounts = await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.ParentId == null);

                    if (!rootAccounts.Any())
                        return "1"; // First root account

                    var maxCode = rootAccounts
                        .Where(x => int.TryParse(x.Code, out _))
                        .Select(x => int.Parse(x.Code))
                        .DefaultIfEmpty(0)
                        .Max();

                    return (maxCode + 1).ToString();
                }
                else
                {
                    // Get parent account to determine the code pattern
                    var parentAccount = await _unitOfWork.TableRepository<TbChartOfAccount>().FindByIdAsync(parentId.Value);
                    if (parentAccount == null)
                        throw new ArgumentException("Parent account not found");

                    // Get all children of this parent
                    var childAccounts = await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.ParentId == parentId);

                    string parentCode = parentAccount.Code;

                    if (!childAccounts.Any())
                    {
                        // First child account
                        return parentCode + "1";
                    }

                    // Find the highest child code number
                    var childCodes = childAccounts
                        .Where(x => x.Code.StartsWith(parentCode) && x.Code.Length > parentCode.Length)
                        .Select(x => x.Code.Substring(parentCode.Length))
                        .Where(x => int.TryParse(x, out _))
                        .Select(x => int.Parse(x))
                        .DefaultIfEmpty(0)
                        .Max();

                    return parentCode + (childCodes + 1).ToString();
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error generating next account code");
                throw new Exception("Error generating next account code", ex);
            }
        }

        // New method to get account details by ID
        public async Task<ChartOfAccountDto> GetAccountByIdAsync(Guid accountId)
        {
            try
            {
                var entity = await _unitOfWork.TableRepository<TbChartOfAccount>().FindByIdAsync(accountId);
                return entity != null ? _mapper.MapModel<TbChartOfAccount, ChartOfAccountDto>(entity) : null;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting account by ID");
                throw new Exception("Error getting account by ID", ex);
            }
        }


        public async Task<byte[]> ExportAccountsToExcelAsync()
        {
            var data = await _vwChartOfAccountService.GetAllAsync();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Accounts");

                // ✅ عناوين الأعمدة
                ws.Cell(1, 1).Value = ErpResources.AccountCode;
                ws.Cell(1, 2).Value = ErpResources.AccountName;
                ws.Cell(1, 3).Value = ErpResources.AccountCategory;
                ws.Cell(1, 4).Value = ErpResources.AccountNature;
                ws.Cell(1, 5).Value = ErpResources.MainAccount;
                ws.Cell(1, 6).Value = FormResources.Description;


                int row = 2;
                foreach (var item in data)
                {
                    ws.Cell(row, 1).Value = item.Code;
                    ws.Cell(row, 2).Value = item.Name;
                    ws.Cell(row, 3).Value = item.AccountCategory.GetLocalizedName();
                    ws.Cell(row, 4).Value = item.AccountNature.GetLocalizedName();
                    ws.Cell(row, 5).Value = string.Format(item.ParentCode + "- " + item.ParenName);
                    ws.Cell(row, 6).Value = item.Description;
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }


        /// <summary>
        /// Creates the standard IFRS chart of accounts for a new organization
        /// </summary>
        /// <param name="organizationId">The organization ID to create accounts for</param>
        /// <param name="userId">The user ID creating the accounts</param>
        /// <returns>True if successful, false otherwise</returns>
        public async Task<bool> CreateDefaultIFRSAccountsAsync(Guid organizationId)
        {
            // Validate input
            //if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));
            //if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                _logger.Information($"Creating default IFRS accounts for organization {organizationId}");

                // Check if accounts already exist for this organization
                var existingAccounts = await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.OrganizationId == organizationId);
                if (existingAccounts.Any())
                {
                    _logger.Warning($"Accounts already exist for organization {organizationId}. Skipping default account creation.");
                    return true; // Already exists, consider it successful
                }

                var defaultAccounts = GetDefaultIFRSAccounts(organizationId);
                var savedAccountIds = new Dictionary<string, Guid>();

                // Create accounts in hierarchical order (parents first, then children)
                var accountsByLevel = defaultAccounts
                    .GroupBy(a => GetAccountLevel(a.Code))
                    .OrderBy(g => g.Key)
                    .ToList();

                foreach (var levelGroup in accountsByLevel)
                {
                    foreach (var account in levelGroup)
                    {
                        // Set ParentId based on the parent code stored in Description
                        if (!string.IsNullOrEmpty(account.Description) && account.Description.StartsWith("PARENT:"))
                        {
                            var parentCode = account.Description.Substring("PARENT:".Length);
                            if (savedAccountIds.ContainsKey(parentCode))
                            {
                                account.ParentId = savedAccountIds[parentCode];
                            }
                            account.Description = null; // Clear the temporary parent indicator
                        }

                        // Save the account
                        account.CreatedDateUtc = DateTime.UtcNow;
                        var result = await _unitOfWork.TableRepository<TbChartOfAccount>().SaveAsync(account);
                        if (!result.Success)
                        {
                            _logger.Error($"Failed to create account {account.Code} - {account.NameEn}");
                            throw new Exception($"Failed to create account {account.Code}");
                        }

                        // Store the saved account ID for child accounts to reference
                        savedAccountIds[account.Code] = account.Id;

                        _logger.Debug($"Created account: {account.Code} - {account.NameEn} (ID: {account.Id})");
                    }
                }

                _logger.Information($"Successfully created {defaultAccounts.Count} default IFRS accounts for organization {organizationId}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error creating default IFRS accounts for organization {organizationId}");
                throw new Exception("Error creating default IFRS accounts", ex);
            }
        }

        /// <summary>
        /// Creates default accounting settings after chart of accounts is created
        /// </summary>
        public async Task<bool> CreateDefaultAccountingSettingsAsync(Guid organizationId)
        {
            try
            {
                _logger.Information($"Creating default accounting settings for organization {organizationId}");

                // Check if settings already exist
                var existingSettings = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().GetAsync(
                    x => x.OrganizationId == organizationId
                );

                if (existingSettings.Any())
                {
                    _logger.Warning($"Accounting settings already exist for organization {organizationId}");
                    return true;
                }

                // Get the accounts we need by their codes
                var accounts = await _unitOfWork.TableRepository<TbChartOfAccount>().GetAsync(x => x.OrganizationId == organizationId);

                var cashAccount = accounts.FirstOrDefault(a => a.Code == "111"); // النقدية
                var inventoryAccount = accounts.FirstOrDefault(a => a.Code == "113"); // المخزون
                var receivablesAccount = accounts.FirstOrDefault(a => a.Code == "112"); // العملاء
                var payablesAccount = accounts.FirstOrDefault(a => a.Code == "211"); // الموردين
                var salesRevenueAccount = accounts.FirstOrDefault(a => a.Code == "41"); // المبيعات
                var cogsAccount = accounts.FirstOrDefault(a => a.Code == "51"); // تكلفة البضاعة
                var expensesAccount = accounts.FirstOrDefault(a => a.Code == "52"); // المصروفات التشغيلية

                // Validate required accounts exist
                if (cashAccount == null || inventoryAccount == null || receivablesAccount == null ||
                    payablesAccount == null || salesRevenueAccount == null || cogsAccount == null)
                {
                    _logger.Error("Required default accounts not found");
                    throw new Exception("Cannot create accounting settings: Required accounts missing");
                }

                // Create the settings record
                var settings = new TbOrganizationAccountingSetting
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = organizationId,
                    CashAccountId = cashAccount.Id,
                    InventoryAccountId = inventoryAccount.Id,
                    AccountsReceivableId = receivablesAccount.Id,
                    AccountsPayableId = payablesAccount.Id,
                    SalesRevenueAccountId = salesRevenueAccount.Id,
                    COGSAccountId = cogsAccount.Id,
                    ExpensesAccountId = expensesAccount.Id,
                    AutoPostJournalEntries = true, // Default: auto-post enabled
                };

                var result = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().SaveAsync(settings);

                if (!result.Success)
                {
                    _logger.Error("Failed to create accounting settings");
                    throw new Exception("Failed to create accounting settings");
                }

                _logger.Information($"Successfully created accounting settings for organization {organizationId}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error creating accounting settings for organization {organizationId}");
                throw;
            }
        }

        /// <summary>
        /// Determines the hierarchical level of an account based on its code length
        /// </summary>
        /// <param name="accountCode">The account code</param>
        /// <returns>The hierarchical level (0 for root accounts)</returns>
        private int GetAccountLevel(string accountCode)
        {
            // Level 0: 1000, 2000, 3000, 4000, 5000 (root accounts)
            // Level 1: 1100, 1200, 2100, 2200, etc. (main categories)  
            // Level 2: 1101, 1102, 5201, 5202, etc. (sub-accounts)

            if (accountCode.Length == 4 && accountCode.EndsWith("000"))
                return 0; // Root accounts like 1000, 2000
            else if (accountCode.Length == 4 && accountCode.EndsWith("00"))
                return 1; // Main categories like 1100, 1200
            else
                return 2; // Sub-accounts like 1101, 1102, 5201
        }

        /// <summary>
        /// Gets the list of default IFRS accounts
        /// </summary>
        private List<TbChartOfAccount> GetDefaultIFRSAccounts(Guid organizationId)
        {
            var accounts = new List<TbChartOfAccount>();

            // ASSETS (1000-1999)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                //Code = "1000",
                Code = "1",
                NameEn = "Assets",
                NameAr = "الأصول",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active
            });

            // Current Assets (1100-1199)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "11",
                NameEn = "Current Assets",
                NameAr = "الأصول المتداولة",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:1"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "111",
                NameEn = "Cash and Cash Equivalents",
                NameAr = "النقد وما يعادله",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:11"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "112",
                NameEn = "Accounts Receivable",
                NameAr = "الذمم المدينة",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:11"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "113",
                NameEn = "Inventory",
                NameAr = "المخزون",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:11"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "114",
                NameEn = "Prepaid Expenses",
                NameAr = "المصاريف المدفوعة مقدماً",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:11"
            });

            // Non-Current Assets (1200-1299)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "12",
                NameEn = "Non-Current Assets",
                NameAr = "الأصول غير المتداولة",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:1"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "121",
                NameEn = "Property, Plant and Equipment",
                NameAr = "الممتلكات والمصانع والمعدات",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:12"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "122",
                NameEn = "Accumulated Depreciation",
                NameAr = "مجمع الإهلاك",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:12"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "123",
                NameEn = "Intangible Assets",
                NameAr = "الأصول غير الملموسة",
                AccountCategory = AccountCategory.Assets,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:12"
            });

            // LIABILITIES (2000-2999)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "2",
                NameEn = "Liabilities",
                NameAr = "الخصوم",
                AccountCategory = AccountCategory.Liabilities,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active
            });

            // Current Liabilities (2100-2199)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "21",
                NameEn = "Current Liabilities",
                NameAr = "الخصوم المتداولة",
                AccountCategory = AccountCategory.Liabilities,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:2"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "211",
                NameEn = "Accounts Payable",
                NameAr = "الذمم الدائنة",
                AccountCategory = AccountCategory.Liabilities,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:21"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "212",
                NameEn = "Accrued Expenses",
                NameAr = "المصاريف المستحقة",
                AccountCategory = AccountCategory.Liabilities,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:21"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "213",
                NameEn = "Short-term Loans",
                NameAr = "القروض قصيرة الأجل",
                AccountCategory = AccountCategory.Liabilities,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:21"
            });

            // Non-Current Liabilities (2200-2299)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "22",
                NameEn = "Non-Current Liabilities",
                NameAr = "الخصوم غير المتداولة",
                AccountCategory = AccountCategory.Liabilities,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:2"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "221",
                NameEn = "Long-term Loans",
                NameAr = "القروض طويلة الأجل",
                AccountCategory = AccountCategory.Liabilities,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:22"
            });

            // EQUITY (3000-3999)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "3",
                NameEn = "Equity",
                NameAr = "حقوق الملكية",
                AccountCategory = AccountCategory.Equity,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "31",
                NameEn = "Share Capital",
                NameAr = "رأس المال",
                AccountCategory = AccountCategory.Equity,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:3"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "32",
                NameEn = "Retained Earnings",
                NameAr = "الأرباح المحتجزة",
                AccountCategory = AccountCategory.Equity,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:3"
            });

            // REVENUE (4000-4999)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "4",
                NameEn = "Revenue",
                NameAr = "الإيرادات",
                AccountCategory = AccountCategory.Income,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "41",
                NameEn = "Sales Revenue",
                NameAr = "إيرادات المبيعات",
                AccountCategory = AccountCategory.Income,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:4"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "42",
                NameEn = "Service Revenue",
                NameAr = "إيرادات الخدمات",
                AccountCategory = AccountCategory.Income,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:4"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "43",
                NameEn = "Other Revenue",
                NameAr = "الإيرادات الأخرى",
                AccountCategory = AccountCategory.Income,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:4"
            });

            // EXPENSES (5000-5999)
            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "5",
                NameEn = "Expenses",
                NameAr = "المصاريف",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "51",
                NameEn = "Cost of Goods Sold",
                NameAr = "تكلفة البضاعة المباعة",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:5"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "52",
                NameEn = "Operating Expenses",
                NameAr = "مصاريف التشغيل",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:5"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "521",
                NameEn = "Salaries and Wages",
                NameAr = "الرواتب والأجور",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:52"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "522",
                NameEn = "Rent Expense",
                NameAr = "مصاريف الإيجار",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:52"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "523",
                NameEn = "Utilities Expense",
                NameAr = "مصاريف المرافق",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:52"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "524",
                NameEn = "Depreciation Expense",
                NameAr = "مصاريف الإهلاك",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:52"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "53",
                NameEn = "Administrative Expenses",
                NameAr = "المصاريف الإدارية",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:5"
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "54",
                NameEn = "Financial Expenses",
                NameAr = "المصاريف المالية",
                AccountCategory = AccountCategory.Expense,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:5"
            });

            return accounts;
        }
    }
}
