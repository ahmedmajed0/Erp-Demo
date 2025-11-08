using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Product;
using BL.Services.Base;
using ClosedXML.Excel;
using Common.Enumerations.Accounting;
using Common.Extensions;
using DAL.Contracts.Repositories;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Product;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Product;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Accounting.ChartOfAccount
{
    public class ChartOfAccountService : BaseService<TbChartOfAccount, ChartOfAccountDto>, IChartOfAccountService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly ITableRepository<TbChartOfAccount> _baseRepository;
        private readonly IVwChartOfAccountService _vwChartOfAccountService;


        public ChartOfAccountService(
            ILogger logger,
            IBaseMapper mapper,
            ITableRepository<TbChartOfAccount> baseRepository,
            IVwChartOfAccountService vwChartOfAccountService)
            : base(baseRepository, mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _baseRepository = baseRepository;
            _vwChartOfAccountService = vwChartOfAccountService;
        }


        public async Task<bool> SaveAsync(ChartOfAccountDto dto, Guid organizationId, Guid userId)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));

            try
            {
                dto.OrganizationId = organizationId;
                var entity = _mapper.MapModel<ChartOfAccountDto, TbChartOfAccount>(dto);
                var result = await _baseRepository.SaveAsync(entity, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.ChartOfAccounts), ex);
            }
        }

        public async Task<bool> ArchieveAsync(Guid accountId, Guid userId)
        {
            // Validate input
            if (accountId == Guid.Empty) throw new ArgumentNullException(nameof(accountId));
            if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));
            try
            {
                var account = await _baseRepository.FindByIdAsync(accountId);
                account.AccountStatus = AccountStatus.Archived;
                var result = await _baseRepository.SaveAsync(account, userId);
                return result.Success;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.SaveEntityError, ErpResources.ChartOfAccounts), ex);
            }
        }
        public async Task<IEnumerable<ChartOfAccountDto>> GetAllAsync(Guid organizationId)
        {
            // Validate input
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));
            try
            {
                var entities = (await _baseRepository.GetAsync(x => x.OrganizationId == organizationId && x.AccountStatus == AccountStatus.Active)).OrderBy(a => a.CreatedDateUtc);
                return _mapper.MapList<TbChartOfAccount, ChartOfAccountDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.GetEntitiesError, ErpResources.ChartOfAccounts), ex);
            }
        }

        public async Task<IEnumerable<ChartOfAccountDto>> GetArchiveHistoryAsync(Guid organizationId)
        {
            // Validate input
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));
            try
            {
                var entities = (await _baseRepository.GetAsync(x => x.OrganizationId == organizationId && x.AccountStatus == AccountStatus.Archived)).OrderBy(a => a.CreatedDateUtc);
                return _mapper.MapList<TbChartOfAccount, ChartOfAccountDto>(entities);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, ErpResources.ChartOfAccounts);
                throw new Exception(string.Format(ValidationResources.GetEntitiesError, ErpResources.ChartOfAccounts), ex);
            }
        }

        public async Task<IEnumerable<ChartOfAccountDto>> SearchAsync(ChartOfAccountSearchDto searchDto, Guid organizationId)
        {
            // Validate input
            if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));
            try
            {
                var entities = (await _baseRepository.GetAsync(x => x.OrganizationId == organizationId && x.AccountStatus == AccountStatus.Active && 
                (x.NameAr != null && x.NameAr.ToLower().Contains(searchDto.AccountName) || x.NameEn != null && x.NameEn.ToLower().Contains(searchDto.AccountName) ||
                x.Code != null && x.Code.ToLower().Contains(searchDto.Code) ||
                x.AccountCategory != null && x.AccountCategory == searchDto.AccountCategory ||
                x.AccountNature != null && x.AccountNature == searchDto.AccountNature )))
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
        public async Task<string> GetNextAccountCodeAsync(Guid? parentId, Guid organizationId)
        {
            try
            {
                if (parentId == null || parentId == Guid.Empty)
                {
                    // For root accounts, find the highest code and add 1
                    var rootAccounts = await _baseRepository.GetAsync(x =>
                        x.OrganizationId == organizationId && x.ParentId == null);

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
                    var parentAccount = await _baseRepository.FindByIdAsync(parentId.Value);
                    if (parentAccount == null)
                        throw new ArgumentException("Parent account not found");

                    // Get all children of this parent
                    var childAccounts = await _baseRepository.GetAsync(x =>
                        x.OrganizationId == organizationId && x.ParentId == parentId);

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
                var entity = await _baseRepository.FindByIdAsync(accountId);
                return entity != null ? _mapper.MapModel<TbChartOfAccount, ChartOfAccountDto>(entity) : null;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting account by ID");
                throw new Exception("Error getting account by ID", ex);
            }
        }


        public async Task<byte[]> ExportAccountsToExcelAsync(Guid orgainzationId)
        {
            var data = await _vwChartOfAccountService.GetAllAsync(orgainzationId);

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
        public async Task<bool> CreateDefaultIFRSAccountsAsync(Guid organizationId, Guid userId)
        {
            // Validate input
            //if (organizationId == Guid.Empty) throw new ArgumentException(ErpResources.OrganizationNotFound, nameof(organizationId));
            //if (userId == Guid.Empty) throw new ArgumentException(UserResources.UserNotFound, nameof(userId));

            try
            {
                _logger.Information($"Creating default IFRS accounts for organization {organizationId}");

                // Check if accounts already exist for this organization
                var existingAccounts = await _baseRepository.GetAsync(x => x.OrganizationId == organizationId);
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
                        var result = await _baseRepository.SaveAsync(account, userId);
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
                AccountCategory = AccountCategory.Revenue,
                AccountNature = AccountNature.Credit,
                AccountStatus = AccountStatus.Active
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "41",
                NameEn = "Sales Revenue",
                NameAr = "إيرادات المبيعات",
                AccountCategory = AccountCategory.Revenue,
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
                AccountCategory = AccountCategory.Revenue,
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
                AccountCategory = AccountCategory.Revenue,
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
                AccountCategory = AccountCategory.Expenses,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active
            });

            accounts.Add(new TbChartOfAccount
            {
                OrganizationId = organizationId,
                Code = "51",
                NameEn = "Cost of Goods Sold",
                NameAr = "تكلفة البضاعة المباعة",
                AccountCategory = AccountCategory.Expenses,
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
                AccountCategory = AccountCategory.Expenses,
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
                AccountCategory = AccountCategory.Expenses,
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
                AccountCategory = AccountCategory.Expenses,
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
                AccountCategory = AccountCategory.Expenses,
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
                AccountCategory = AccountCategory.Expenses,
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
                AccountCategory = AccountCategory.Expenses,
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
                AccountCategory = AccountCategory.Expenses,
                AccountNature = AccountNature.Debit,
                AccountStatus = AccountStatus.Active,
                Description = "PARENT:5"
            });

            return accounts;
        }
    }
}
