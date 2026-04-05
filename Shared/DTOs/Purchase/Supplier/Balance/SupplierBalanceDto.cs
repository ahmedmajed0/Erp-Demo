using Shared.DTOs.Base;

namespace Shared.DTOs.Purchase.Supplier.Balance
{
    public class SupplierBalanceDto : BaseDto
    {
        public Guid SupplierId { get; set; }
        public decimal DebitTotal { get; set; }
        public decimal CreditTotal { get; set; }
        public decimal Balance { get; set; }
    }
}
