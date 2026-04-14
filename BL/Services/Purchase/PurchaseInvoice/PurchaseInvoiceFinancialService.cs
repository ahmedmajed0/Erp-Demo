using BL.Contracts.Services.Purchase.PurchaseInvoice;
using DAL.Contracts.UnitOfWork;
using Serilog;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceFinancialService : IPurchaseInvoiceFinancialService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public PurchaseInvoiceFinancialService(
            IUnitOfWork unitOfWork,
            ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<decimal> CalculateTotalPaidAmountAsync(Guid invoiceId)
        {
            var paidWithVouchers = await CalculatePaidWithVouchersAsync(invoiceId);
            var paidWithReturns = await CalculatePaidWithReturnsAsync(invoiceId);

            return paidWithVouchers + paidWithReturns;
        }

        public async Task<decimal> CalculatePaidWithVouchersAsync(Guid invoiceId)
        {
            // Hidden logic

            return 0;

        }

        public async Task<decimal> CalculatePaidWithReturnsAsync(Guid invoiceId)
        {
            // Hidden logic
            return 0;
        }

        public async Task<decimal> CalculateTotalReceivedAmountAsync(Guid invoiceId)
        {
            // Hidden logic

            return 0;

        }

    }
}
