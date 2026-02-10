using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Supplier;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Supplier
{
    public class SupplierStatementService : ISupplierStatementService
    {
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IVwSupplierWithBalanceService _vwSupplierWithBalanceService;
        private readonly ISpSupplierFinancialSummaryService _spSupplierFinancialSummaryService;
        public SupplierStatementService(
            IPurchaseInvoiceService purchaseInvoiceService,
            IVwSupplierWithBalanceService vwSupplierWithBalanceService,
            ISpSupplierFinancialSummaryService spSupplierFinancialSummaryService)
        {
            _purchaseInvoiceService = purchaseInvoiceService;
            _vwSupplierWithBalanceService = vwSupplierWithBalanceService;
            _spSupplierFinancialSummaryService = spSupplierFinancialSummaryService;
        }
        public async Task<SupplierStatementDto> GetSupplierStatementAsync(Guid supplierId)
        {
            try
            {

                var supplierStatementDto = new SupplierStatementDto
                {
                    Supplier = await _vwSupplierWithBalanceService.FindBySupplierIdAsync(supplierId),
                    FinancialSummary = await _spSupplierFinancialSummaryService.FindBySupplierIdAsync(supplierId)
                };
                return supplierStatementDto;
            }
            catch (Exception ex)
            {
                // Log the exception (logging mechanism not shown here)
                throw new ApplicationException("An error occurred while retrieving the supplier statement.", ex);
            }
        }
    }
}
