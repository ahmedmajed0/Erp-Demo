using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Supplier;
using Common.Enumerations.Accounting;
using Common.Enumerations.Payment;
using Common.Enumerations.Product;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Accounting.OrganizationAccSetting;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.SupplierPaymentVoucher;
using Domains.Entities.Tax;
using Domains.Entities.Warehouse;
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

                var invoice = await _unitOfWork.TableRepository<TbPurchaseInvoice>().FindAsyncNoTracking(a => a.Id == invoiceId);

                if (invoice == null)
                    return OperationResult.FailureResult("Invoice not found");

                var settings = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().FindAsyncNoTracking(a => a.OrganizationId == invoice.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult("Auto posting is enabled, no manual entry created");


                var entry = new TbJournalEntry
                {
                    OrganizationId = invoice.OrganizationId,
                    ReferenceId = invoice.Id,
                    ReferenceType = JournalReferenceType.PurchaseInvoice,
                    EntryDateUtc = invoice.IssueDateUtc,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    Description = $"Purchase Invoice {invoice.ReferenceCode}"
                };

                await _unitOfWork.BeginTransactionAsync();

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(entry);

                var warehouse = await _unitOfWork.TableRepository<TbWarehouse>().FindAsyncNoTracking(a => a.Id == invoice.WarehouseId);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();

                var invoiceItems = await _unitOfWork.TableRepository<TbPurchaseInvoiceItem>().GetAsync(item => item.InvoiceId == invoiceId);

                decimal inventoryTotal = invoiceItems
                    .Where(i => i.ProductType == ProductType.InventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal nonInventoryTotal = invoiceItems
                    .Where(i => i.ProductType == ProductType.NonInventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal servicesTotal = invoiceItems
                    .Where(i => i.ProductType == ProductType.Service)
                    .Sum(i => i.SubTotal);

                // Debit Inventory
                if (inventoryTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = warehouse?.AccountId ?? settings.InventoryAccountId,
                        Debit = inventoryTotal,
                        Credit = 0,
                        Notes = "Inventory Products"
                    });
                }

                if (nonInventoryTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.ExpensesAccountId, // أو حساب خاص
                        Debit = nonInventoryTotal,
                        Credit = 0,
                        Notes = "Non-Inventory Products"
                    });
                }

                if (servicesTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.ExpensesAccountId,
                        Debit = servicesTotal,
                        Credit = 0,
                        Notes = "Services"
                    });
                }

                // Input VAT - كل ضريبة على حسابها
                if (invoice.TotalTax > 0)
                {
                    var taxGroups = invoiceItems
                        .Where(i => i.TaxAmount > 0)
                        .GroupBy(i => i.TaxId)
                        .ToList();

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
                            Debit = taxTotal,    // ✅ Debit عشان Input VAT أصل
                            Credit = 0,
                            Notes = $"Input VAT - {tax.NameEn} ({tax.Rate}%)"
                        });
                    }
                }

                // Credit Accounts Payable
                var payableLine = new TbJournalEntryLine
                {
                    JournalEntryId = result.Id,
                    AccountId = settings.AccountsPayableId,
                    SupplierId = invoice.SupplierId,
                    Debit = 0,
                    Credit = invoice.NetTotal,
                    Notes = "Accounts Payable"
                };
                lines.Add(payableLine);

                //  تحديث رصيد المورد (يزيد)
                await _supplierBalanceService.UpdateSupplierBalanceAsync(payableLine);

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating purchase invoice journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        public async Task<OperationResult> CreatePurchaseReturnEntryAsync(Guid purchaseReturnId)
        {
            try
            {
                var purchaseReturn = await _unitOfWork.TableRepository<TbPurchaseReturn>().FindAsyncNoTracking(a => a.Id == purchaseReturnId);

                if (purchaseReturn == null)
                    return OperationResult.FailureResult("Purchase Return not found");

                var settings = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>().FindAsyncNoTracking(a => a.OrganizationId == purchaseReturn.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult("Auto posting is enabled, no manual entry created");

                var entry = new TbJournalEntry
                {
                    OrganizationId = purchaseReturn.OrganizationId,
                    ReferenceId = purchaseReturn.Id,
                    ReferenceType = JournalReferenceType.PurchaseReturn,
                    EntryDateUtc = purchaseReturn.ReturnDateUtc,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    Description = $"Purchase Return {purchaseReturn.ReferenceCode}"
                };

                await _unitOfWork.BeginTransactionAsync();

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(entry);

                var warehouse = await _unitOfWork.TableRepository<TbWarehouse>().FindAsyncNoTracking(a => a.Id == purchaseReturn.WarehouseId);

                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();

                var returnItems = await _unitOfWork.TableRepository<TbPurchaseReturnItem>().GetAsync(item => item.PurchaseReturnId == purchaseReturnId);

                decimal inventoryTotal = returnItems
                    .Where(i => i.ProductType == ProductType.InventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal nonInventoryTotal = returnItems
                    .Where(i => i.ProductType == ProductType.NonInventoryProduct)
                    .Sum(i => i.SubTotal);

                decimal servicesTotal = returnItems
                    .Where(i => i.ProductType == ProductType.Service)
                    .Sum(i => i.SubTotal);

                // Debit Accounts Payable
                var payableReductionLine = new TbJournalEntryLine
                {
                    JournalEntryId = result.Id,
                    AccountId = settings.AccountsPayableId,
                    SupplierId = purchaseReturn.SupplierId,
                    Debit = purchaseReturn.NetTotal,
                    Credit = 0,
                    Notes = "Purchase Return - Payable Reduction"
                };
                lines.Add(payableReductionLine);

                //  تحديث رصيد المورد (ينقص)
                await _supplierBalanceService.UpdateSupplierBalanceAsync(payableReductionLine);
                //wht here in debit

                // Credit Inventory
                if (inventoryTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = warehouse?.AccountId ?? settings.InventoryAccountId,
                        Debit = 0,
                        Credit = inventoryTotal,
                        Notes = "Inventory Products"
                    });
                }

                if (nonInventoryTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.ExpensesAccountId, // أو حساب خاص
                        Debit = 0,
                        Credit = nonInventoryTotal,
                        Notes = "Non-Inventory Products"
                    });
                }

                if (servicesTotal > 0)
                {
                    lines.Add(new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = settings.ExpensesAccountId,
                        Debit = 0,
                        Credit = servicesTotal,
                        Notes = "Services"
                    });
                }

                // Credit Input VAT Reversal - كل ضريبة على حسابها
                if (purchaseReturn.TotalTax > 0)
                {
                    var taxGroups = returnItems
                        .Where(i => i.TaxAmount > 0)
                        .GroupBy(i => i.TaxId)
                        .ToList();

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
                            Credit = taxTotal,    // ✅ Credit عشان عكس Input VAT
                            Notes = $"Input VAT Reversal - {tax.NameEn} ({tax.Rate}%)"
                        });
                    }
                }


                if (lines.Sum(a => a.Debit) != lines.Sum(a => a.Credit))
                    OperationResult.FailureResult("Unbalanced while saving  in journal entry");

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating purchase return journal entry", ex);
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        public async Task<OperationResult> CreateSupplierPaymentEntryAsync(Guid paymentVoucherId)
        {
            try
            {

                // 1. Get the payment voucher
                var voucher = await _unitOfWork.TableRepository<TbSupplierPaymentVoucher>()
                                                .FindAsyncNoTracking(v => v.Id == paymentVoucherId);

                if (voucher == null)
                    return OperationResult.FailureResult("Supplier payment voucher not found");

                if (voucher.Type != PaymentType.Payment)
                    return OperationResult.FailureResult("Invalid voucher type for supplier payment");

                if (voucher.TotalAmount <= 0)
                    return OperationResult.FailureResult("Payment amount must be greater than zero");

                // 2. Get organization accounting settings
                var settings = await _unitOfWork.TableRepository<TbOrganizationAccountingSetting>()
                                                .FindAsyncNoTracking(s => s.OrganizationId == voucher.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult("Auto posting is enabled, no manual entry created");

                //if (!settings.AllowNegativeSupplierBalance)
                //{
                //    var supplierBalance = await _supplierBalanceService.GetSupplierBalanceAsync(voucher.SupplierId);
                //    // لازم المورد يكون دائن (ليه فلوس عندك)
                //    if (supplierBalance.Balance <= 0)
                //    {
                //        return OperationResult.FailureResult(
                //            $"Cannot pay supplier. Supplier balance is {supplierBalance.Balance} " +
                //            "(supplier has no payable balance)"
                //        );
                //    }

                //    if (voucher.TotalAmount > supplierBalance.Balance)
                //        return OperationResult.FailureResult($"Payment amount ({voucher.TotalAmount}) exceeds supplier payable balance ({supplierBalance.Balance})");
                //}

                // 3. Create journal entry header
                var journalEntry = new TbJournalEntry
                {
                    OrganizationId = voucher.OrganizationId,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    ReferenceId = voucher.Id,
                    ReferenceType = JournalReferenceType.SupplierPayment,
                    EntryDateUtc = voucher.PaymentDate,
                    Description = $"Supplier Payment {voucher.ReferenceCode}"
                };

                await _unitOfWork.BeginTransactionAsync();

                var createdEntry = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                // 4. Prepare journal lines
                List<TbJournalEntryLine> lines = new List<TbJournalEntryLine>();

                // Debit: Supplier account (Accounts Payable)
                var payableReductionLine = new TbJournalEntryLine
                {
                    JournalEntryId = createdEntry.Id,
                    AccountId = settings.AccountsPayableId,
                    SupplierId = voucher.SupplierId,  // ✅ مهم جداً!
                    Debit = voucher.TotalAmount,
                    Credit = 0,
                    Notes = "Supplier Payment - Payable Reduction"
                };
                lines.Add(payableReductionLine);

                //  تحديث رصيد المورد (ينقص)
                await _supplierBalanceService.UpdateSupplierBalanceAsync(payableReductionLine);

                // Credit: Cash/Bank account used for payment
                lines.Add(new TbJournalEntryLine
                {
                    JournalEntryId = createdEntry.Id,
                    AccountId = voucher.AccountId,
                    Debit = 0,
                    Credit = voucher.TotalAmount
                });
                // may be conatin wht line here in credit

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult("Supplier payment journal entry created successfully");
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating supplier payment journal entry", ex);
                return OperationResult.FailureResult("Unexpected error occurred");
            }
        }

        public async Task<OperationResult> CreateRefundFromSupplierEntryAsync(Guid paymentVoucherId)
        {
            try
            {

                var voucher = await _unitOfWork
                    .TableRepository<TbSupplierPaymentVoucher>()
                    .FindAsyncNoTracking(v => v.Id == paymentVoucherId);

                if (voucher == null)
                    return OperationResult.FailureResult("Supplier refund voucher not found");

                if (voucher.Type != PaymentType.Refund)
                    return OperationResult.FailureResult("Invalid voucher type for supplier refund");

                if (voucher.TotalAmount <= 0)
                    return OperationResult.FailureResult("Payment amount must be greater than zero");


                var settings = await _unitOfWork
                    .TableRepository<TbOrganizationAccountingSetting>()
                    .FindAsyncNoTracking(s => s.OrganizationId == voucher.OrganizationId);

                if (settings == null)
                    return OperationResult.FailureResult("Accounting settings not configured");

                if (!settings.AllowNegativeSupplierBalance)
                {
                    var supplierBalance = await _supplierBalanceService.GetSupplierBalanceAsync(voucher.SupplierId);

                    if (supplierBalance == null)
                        return OperationResult.FailureResult("Supplier balance not found");

                    if (supplierBalance.Balance <= 0)
                        return OperationResult.FailureResult($"Supplier has no credit balance. Current balance: {supplierBalance.Balance}");

                    if (voucher.TotalAmount > supplierBalance.Balance)
                        return OperationResult.FailureResult($"Refund amount exceeds supplier balance ({supplierBalance.Balance})");
                }

                if (!settings.AutoPostJournalEntries)
                    return OperationResult.SuccessResult();



                await _unitOfWork.BeginTransactionAsync(); //  i opened the transaction after validations

                var journalEntry = new TbJournalEntry
                {
                    OrganizationId = voucher.OrganizationId,
                    ReferenceId = voucher.Id,
                    ReferenceType = JournalReferenceType.SupplierRefund,
                    ReferenceCode = await _journalEntryService.GenerateNextReferenceCodeAsync(),
                    EntryDateUtc = voucher.PaymentDate,
                    Description = $"Supplier Refund {voucher.ReferenceCode}"
                };

                var result = await _unitOfWork.TableRepository<TbJournalEntry>().CreateAsync(journalEntry);

                var lines = new List<TbJournalEntryLine>
                {
                    // Debit Cash / Bank
                    new TbJournalEntryLine
                    {
                        JournalEntryId = result.Id,
                        AccountId = voucher.AccountId,
                        Debit = voucher.TotalAmount,
                        Credit = 0
                    },
                };

                // Credit Accounts Payable
                var payableLine = new TbJournalEntryLine
                {
                    JournalEntryId = result.Id,
                    AccountId = settings.AccountsPayableId,
                    SupplierId = voucher.SupplierId,
                    Debit = 0,
                    Credit = voucher.TotalAmount,
                    Notes = "Accounts Payable"
                };
                lines.Add(payableLine);

                //  تحديث رصيد المورد (يزيد)
                await _supplierBalanceService.UpdateSupplierBalanceAsync(payableLine);

                await _unitOfWork.TableRepository<TbJournalEntryLine>().AddRangeAsync(lines);

                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                _logger.Error("Error while creating supplier refund journal entry", ex);
                return OperationResult.FailureResult("Unexpected error occurred");
            }
        }
    }
}
