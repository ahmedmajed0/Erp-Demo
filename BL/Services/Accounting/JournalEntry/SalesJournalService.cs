using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Customer;
using Common.Enumerations.Accounting;
using Common.Enumerations.CustomerPaymentVoucher;
using Common.Enumerations.Product;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Accounting.OrganizationAccSetting;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.Tax;
using Resources;
using Serilog;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Accounting.JournalEntry
{
    public class SalesJournalService : ISalesJournalService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntryService _journalEntryService;
        private readonly ICustomerBalanceService _customerBalanceService;

        public SalesJournalService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IJournalEntryService journalEntryService,
            ICustomerBalanceService customerBalanceService)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _journalEntryService = journalEntryService;
            _customerBalanceService = customerBalanceService;
        }

        /// <summary>
        /// Creates journal entry for sales invoice
        /// Debit: Accounts Receivable | Credit: Sales Revenue
        /// </summary>
        public async Task<OperationResult> CreateSalesInvoiceEntryAsync(Guid salesInvoiceId)
        {
            try
            {
                var invoice = await _unitOfWork.TableRepository<TbSalesInvoice>()
                    .FindAsyncNoTracking(a => a.Id == salesInvoiceId);

                #region Validation
                if (invoice == null)
                    return OperationResult.FailureResult("Sales invoice not found");

                var settings = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>()
                    .FindAsyncNoTracking(a => a.OrganizationId == invoice.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                #endregion

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult("Auto posting is enabled, no manual entry created");

                var entry = new TbJournalEntry
                {
                    OrganizationId = invoice.OrganizationId,
                    ReferenceId = invoice.Id,
                    ReferenceType = JournalReferenceType.SalesInvoice,
                    EntryDateUtc = invoice.IssueDateUtc,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    Description = $"Sales Invoice {invoice.ReferenceCode}"
                };

                await _unitOfWork.BeginTransactionAsync();

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(entry);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();

                var invoiceItems = await _unitOfWork.TableRepository<TbSalesInvoiceItem>()
                    .GetAsync(item => item.SalesInvoiceId == salesInvoiceId);

                // ✅ فصل المنتجات حسب النوع
                decimal inventoryRevenueTotal = invoiceItems
                    .Where(i => i.ProductType == ProductType.InventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal nonInventoryRevenueTotal = invoiceItems
                    .Where(i => i.ProductType == ProductType.NonInventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal servicesRevenueTotal = invoiceItems
                    .Where(i => i.ProductType == ProductType.Service)
                    .Sum(i => i.SubTotal);

                // ✅ حساب COGS الصحيح (من التكلفة مش السعر)
                decimal inventoryCostTotal = invoiceItems
                    .Where(i => i.ProductType == ProductType.InventoryProduct)
                    .Sum(i => i.CostPerUnit * i.Quantity);  // ✅ التكلفة الفعلية

                // 1️⃣ Debit: Accounts Receivable (إجمالي الفاتورة)

                var receivableLine = new TbJournalEntryLine
                {
                    JournalEntryId = result.Id,
                    AccountId = settings.AccountsReceivableId,
                    CustomerId = invoice.CustomerId,  // ✅ مهم جداً!
                    Debit = invoice.NetTotal,
                    Credit = 0,
                    Notes = "Customer Receivable"
                };

                lines.Add(receivableLine);


                // 2️⃣ Credit: Sales Revenue (إيراد السلع المخزنية)
                if (inventoryRevenueTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.SalesRevenueAccountId,  // ✅ مش SalesRevenueAccountId
                        Debit = 0,
                        Credit = inventoryRevenueTotal,
                        Notes = "Inventory Products Revenue"
                    });
                }

                // 3️⃣ Credit: Non-Inventory Revenue (لو فيه)
                if (nonInventoryRevenueTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.SalesRevenueAccountId,
                        Debit = 0,
                        Credit = nonInventoryRevenueTotal,
                        Notes = "Non-Inventory Products Revenue"
                    });
                }

                // 4️⃣ Credit: Services Revenue (لو فيه)
                if (servicesRevenueTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.SalesRevenueAccountId,
                        Debit = 0,
                        Credit = servicesRevenueTotal,
                        Notes = "Services Revenue"
                    });
                }

                // 5️⃣ Credit: Output VAT 
                if (invoice.TotalTax > 0)
                {
                    var taxGroups = invoiceItems
                        .Where(i => i.TaxAmount > 0)
                        .GroupBy(i => i.TaxId)
                        .ToList();

                    // ✅ جيب كل الضرائب مرة واحدة بدل N queries
                    var taxIds = taxGroups.Select(g => g.Key).ToList();
                    var taxes = await _unitOfWork.TableRepository<TbTax>()
                        .GetAsync(t => taxIds.Contains(t.Id));

                    foreach (var taxGroup in taxGroups)
                    {
                        var tax = taxes.FirstOrDefault(t => t.Id == taxGroup.Key);
                        if (tax == null) continue;

                        decimal taxTotal = taxGroup.Sum(i => i.TaxAmount);

                        lines.Add(new TbJournalEntryLine
                        {
                            JournalEntryId = result.Id,
                            AccountId = tax.AccountId,
                            Debit = 0,
                            Credit = taxTotal,
                            Notes = $"Output VAT - {tax.NameEn} ({tax.Rate}%)"
                        });
                    }
                }

                // 6️⃣ قيد COGS (للمنتجات المخزنية فقط)
                if (inventoryCostTotal > 0)
                {
                    // Debit: COGS
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.COGSAccountId,
                        Debit = inventoryCostTotal,  // ✅ التكلفة الفعلية
                        Credit = 0,
                        Notes = "Cost of Goods Sold"
                    });

                    // Credit: Inventory
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.InventoryAccountId,
                        Debit = 0,
                        Credit = inventoryCostTotal,
                        Notes = "Inventory Reduction"
                    });
                }

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                // ✅ تحديث رصيد العميل
                await _customerBalanceService.UpdateCustomerBalance(receivableLine);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating sales invoice journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        /// <summary>
        /// Creates journal entry for sales return
        /// Debit: Sales Returns | Credit: Accounts Receivable
        /// </summary>
        /// <summary>
        /// Creates journal entry for sales return
        /// Debit: Sales Returns | Credit: Accounts Receivable
        /// </summary>
        public async Task<OperationResult> CreateSalesReturnEntryAsync(Guid salesReturnId)
        {
            try
            {
                var salesReturn = await _unitOfWork
                    .TableRepository<TbSalesReturn>()
                    .FindAsyncNoTracking(a => a.Id == salesReturnId);

                #region Validation
                if (salesReturn == null)
                    return OperationResult.FailureResult("Sales return not found");

                var settings = await _unitOfWork
                    .TableRepository<TbOrganizationAccountingSetting>()
                    .FindAsyncNoTracking(a => a.OrganizationId == salesReturn.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                #endregion

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult();

                var entry = new TbJournalEntry
                {
                    OrganizationId = salesReturn.OrganizationId,
                    ReferenceId = salesReturn.Id,
                    ReferenceType = JournalReferenceType.SalesReturn,
                    EntryDateUtc = salesReturn.ReturnDateUtc,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    Description = $"Sales Return {salesReturn.ReferenceCode}"
                };

                await _unitOfWork.BeginTransactionAsync();

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(entry);

                List<TbJournalEntryLine> lines = new();

                // ✅ جلب تفاصيل المرتجعات
                var returnItems = await _unitOfWork
                    .TableRepository<TbSalesReturnItem>()
                    .GetAsync(i => i.SalesReturnId == salesReturnId);

                // ✅ فصل المنتجات حسب النوع
                decimal inventoryRevenueTotal = returnItems
                    .Where(i => i.ProductType == ProductType.InventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal nonInventoryRevenueTotal = returnItems
                    .Where(i => i.ProductType == ProductType.NonInventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal servicesRevenueTotal = returnItems
                    .Where(i => i.ProductType == ProductType.Service)
                    .Sum(i => i.SubTotal);

                // ✅ حساب COGS الصحيح (من التكلفة)
                decimal inventoryCostTotal = returnItems
                    .Where(i => i.ProductType == ProductType.InventoryProduct)
                    .Sum(i => i.CostPerUnit * i.ReturnedQuantity);  // ✅ التكلفة الفعلية

                // 1️⃣ Debit: Sales Returns - Inventory Products (عكس الإيراد)
                if (inventoryRevenueTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.SalesReturnAccountId,
                        Debit = inventoryRevenueTotal,
                        Credit = 0,
                        Notes = "Inventory Products Sales Return"
                    });
                }

                // 2️⃣ Debit: Sales Returns - Non-Inventory Products
                if (nonInventoryRevenueTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.SalesReturnAccountId,
                        Debit = nonInventoryRevenueTotal,
                        Credit = 0,
                        Notes = "Non-Inventory Products Sales Return"
                    });
                }

                // 3️⃣ Debit: Sales Returns - Services
                if (servicesRevenueTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.SalesReturnAccountId,
                        Debit = servicesRevenueTotal,
                        Credit = 0,
                        Notes = "Services Sales Return"
                    });
                }

                // 4️⃣ Debit: Output VAT (عكس الضريبة)
                if (salesReturn.TotalTax > 0)
                {
                    var taxGroups = returnItems
                        .Where(i => i.TaxAmount > 0)
                        .GroupBy(i => i.TaxId)
                        .ToList();

                    // ✅ جيب كل الضرائب مرة واحدة
                    var taxIds = taxGroups.Select(g => g.Key).ToList();
                    var taxes = await _unitOfWork.TableRepository<TbTax>()
                        .GetAsync(t => taxIds.Contains(t.Id));

                    foreach (var taxGroup in taxGroups)
                    {
                        var tax = taxes.FirstOrDefault(t => t.Id == taxGroup.Key);
                        if (tax == null) continue;

                        decimal taxTotal = taxGroup.Sum(i => i.TaxAmount);

                        lines.Add(new TbJournalEntryLine
                        {
                            JournalEntryId = result.Id,
                            AccountId = tax.AccountId,
                            Debit = taxTotal,   // ✅ Debit عشان عكس
                            Credit = 0,
                            Notes = $"Output VAT Reversal - {tax.NameEn} ({tax.Rate}%)"
                        });
                    }
                }

                // 5️⃣ Credit: Accounts Receivable (تقليل رصيد العميل)
                var receivableReductionLine = new TbJournalEntryLine
                {
                    JournalEntryId = result.Id,
                    AccountId = settings.AccountsReceivableId,
                    CustomerId = salesReturn.CustomerId,  // ✅ مهم جداً!
                    Debit = 0,
                    Credit = salesReturn.NetTotal,  // ✅ المبلغ الإجمالي (شامل الضريبة)
                    Notes = "Accounts Receivable Reduction"
                };
                lines.Add(receivableReductionLine);

                // ✅ تحديث رصيد العميل (تقليل)
                await _customerBalanceService.UpdateCustomerBalance(receivableReductionLine);


                // 6️⃣ قيد COGS & Inventory (للمنتجات المخزنية فقط)
                if (inventoryCostTotal > 0)
                {
                    // Debit: Inventory (رجوع البضاعة للمخزن)
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.InventoryAccountId,
                        Debit = inventoryCostTotal,  // ✅ التكلفة الفعلية
                        Credit = 0,
                        Notes = "Inventory Return"
                    });

                    // Credit: COGS (عكس التكلفة)
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.COGSAccountId,
                        Debit = 0,
                        Credit = inventoryCostTotal,
                        Notes = "COGS Reversal"
                    });
                }

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);
                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating sales return journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }


        /// <summary>
        /// Creates journal entry for customer payment (collection)
        /// Debit: Cash/Bank | Credit: Accounts Receivable
        /// </summary>
        public async Task<OperationResult> CreateCustomerReceiptEntryAsync(Guid paymentVoucherId)
        {
            try
            {
                var voucher = await _unitOfWork.TableRepository<TbCustomerPaymentVoucher>()
                    .FindAsyncNoTracking(v => v.Id == paymentVoucherId);

                #region Validation

                if (voucher == null)
                    return OperationResult.FailureResult("Customer payment voucher not found");

                if (voucher.Type != CustomerVoucherType.Receipt)
                    return OperationResult.FailureResult("Invalid voucher type for customer payment");

                if (voucher.TotalAmount <= 0)
                    return OperationResult.FailureResult("Payment amount must be greater than zero");

                var settings = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>()
                    .FindAsyncNoTracking(s => s.OrganizationId == voucher.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");


                //  أولاً تحقق من رصيد العميل لو AllowNegativeCustomerBalance = false
                if (!settings.AllowNegativeCustomerBalance)
                {
                    var customerBalance = await _customerBalanceService.GetCustomerBalanceAsync(voucher.CustomerId);
                    if (customerBalance == null)
                        return OperationResult.FailureResult("Customer balance not found");

                    if (customerBalance.Balance >= 0)
                    {
                        return OperationResult.FailureResult(
                            $"Cannot record payment. Customer balance is {customerBalance.Balance} (no outstanding debt)"
                        );
                    }

                    decimal creditBalance = Math.Abs(customerBalance.Balance);
                    if (voucher.TotalAmount > creditBalance)
                    {
                        return OperationResult.FailureResult(
                            $"Payment amount ({voucher.TotalAmount}) exceeds customer outstanding balance ({creditBalance})"
                        );
                    }
                }

                #endregion

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult("Auto posting is enabled, no manual entry created");

                var journalEntry = new TbJournalEntry
                {
                    OrganizationId = voucher.OrganizationId,
                    ReferenceId = voucher.Id,
                    ReferenceType = JournalReferenceType.CustomerPayment,
                    EntryDateUtc = voucher.PaymentDate,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    Description = $"Customer Payment {voucher.ReferenceCode}"
                };

                await _unitOfWork.BeginTransactionAsync();

                var createdEntry = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();

                // Debit: Cash/Bank (استلام الفلوس)
                lines.Add(new TbJournalEntryLine
                {
                    JournalEntryId = createdEntry.Id,
                    AccountId = voucher.AccountId,
                    Debit = voucher.TotalAmount,
                    Credit = 0
                });

                // Credit: Accounts Receivable (الدين على العميل قل)
                var receivableReductionLine = new TbJournalEntryLine
                {
                    JournalEntryId = createdEntry.Id,
                    AccountId = settings.AccountsReceivableId,
                    CustomerId = voucher.CustomerId,  // ✅ مهم جداً!
                    Debit = 0,
                    Credit = voucher.TotalAmount,
                    Notes = "Customer Payment - Receivable Reduction"
                };
                lines.Add(receivableReductionLine);

                // ✅ تحديث رصيد العميل (ينقص)
                await _customerBalanceService.UpdateCustomerBalance(receivableReductionLine);


                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult("Customer payment journal entry created successfully");
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating customer payment journal entry", ex);
                return OperationResult.FailureResult("Unexpected error occurred");
            }
        }

        /// <summary>
        /// Creates journal entry for refund to customer
        /// Debit: Accounts Receivable | Credit: Cash/Bank                    
        /// </summary>
        public async Task<OperationResult> CreateRefundToCustomerEntryAsync(Guid paymentVoucherId)
        {
            try
            {
                var voucher = await _unitOfWork
                    .TableRepository<TbCustomerPaymentVoucher>()
                    .FindAsyncNoTracking(v => v.Id == paymentVoucherId);

                #region Validation

                if (voucher == null)
                    return OperationResult.FailureResult("Customer refund voucher not found");

                var settings = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().FindAsyncNoTracking(s => s.OrganizationId == voucher.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                // ✅ تحقق من الرصيد فقط إذا AllowNegativeCustomerBalance = false
                if (!settings.AllowNegativeCustomerBalance)
                {
                    var customerBalance = await _customerBalanceService.GetCustomerBalanceAsync(voucher.CustomerId);

                    if (customerBalance == null)
                        return OperationResult.FailureResult("Customer balance not found");

                    // العميل له فلوس عندك؟ (رصيد سلبي)
                    if (customerBalance.Balance >= 0)
                        return OperationResult.FailureResult(
                            $"Cannot refund to customer. Customer balance is {customerBalance.Balance} " +
                            "(customer owes you money or has zero balance)"
                        );

                    decimal creditBalance = Math.Abs(customerBalance.Balance);  // -3000 → 3000
                    if (voucher.TotalAmount > creditBalance)
                        return OperationResult.FailureResult(
                            $"Refund amount ({voucher.TotalAmount}) exceeds customer credit balance ({creditBalance})"
                        );
                }
                #endregion

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult();

                var journalEntry = new TbJournalEntry
                {
                    OrganizationId = voucher.OrganizationId,
                    ReferenceId = voucher.Id,
                    ReferenceType = JournalReferenceType.CustomerRefund,
                    EntryDateUtc = voucher.PaymentDate,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    Description = $"Customer Refund {voucher.ReferenceCode}"
                };


                await _unitOfWork.BeginTransactionAsync();


                var createdEntry = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                List<TbJournalEntryLine> lines = new();

                // Debit: Accounts Receivable (تقليل رصيد العميل الدائن)
                var receivableIncreaseLine = new TbJournalEntryLine
                {
                    JournalEntryId = createdEntry.Id,
                    AccountId = settings.AccountsReceivableId,
                    CustomerId = voucher.CustomerId,  // ✅ مهم جداً!
                    Debit = voucher.TotalAmount,
                    Credit = 0,
                    Notes = "Customer Refund - Receivable Increase"
                };
                lines.Add(receivableIncreaseLine);

                // ✅ تحديث رصيد العميل (يزيد)
                await _customerBalanceService.UpdateCustomerBalance(receivableIncreaseLine);


                // Credit: Cash / Bank
                lines.Add(new TbJournalEntryLine
                {
                    JournalEntryId = createdEntry.Id,
                    AccountId = voucher.AccountId, // خزنة / بنك
                    Debit = 0,
                    Credit = voucher.TotalAmount
                });

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);
                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult("Customer refund journal entry created successfully");
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating customer refund journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

    }
}