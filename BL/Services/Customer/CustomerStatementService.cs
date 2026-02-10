using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Sales.SalesInvoice;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Shared.DTOs.Customer;
using Shared.DTOs.Sales.SearchDto;

namespace BL.Services.Customer
{
    public class CustomerStatementService : ICustomerStatementService
    {
        private readonly ISalesInvoiceService _salesInvoiceService;
        private readonly IVwCustomersWithBalanceService _vwCustomersWithBalanceService;
        private readonly ISpGetCustomerFinancialSummaryService _spGetCustomerFinancialSummaryService;
        public CustomerStatementService(
            ISalesInvoiceService salesInvoiceService,
            IVwCustomersWithBalanceService vwCustomersWithBalanceService,
            ISpGetCustomerFinancialSummaryService spGetCustomerFinancialSummaryService)
        {
            _salesInvoiceService = salesInvoiceService;
            _vwCustomersWithBalanceService = vwCustomersWithBalanceService;
            _spGetCustomerFinancialSummaryService = spGetCustomerFinancialSummaryService;
        }
        public async Task<CustomerStatementDto> GetCustomerStatementAsync(Guid customerId)
        {
            try
            {

                var customerStatementDto = new CustomerStatementDto
                {
                    Customer =await _vwCustomersWithBalanceService.FindByCustomerIdAsync(customerId),
                    FinancialSummary = await _spGetCustomerFinancialSummaryService.FindByCustomerIdAsync(customerId)
                };
                return customerStatementDto;
            }
            catch (Exception ex)
            {
                // Log the exception (logging mechanism not shown here)
                throw new ApplicationException("An error occurred while retrieving the customer statement.", ex);
            }
        }
    }
}
