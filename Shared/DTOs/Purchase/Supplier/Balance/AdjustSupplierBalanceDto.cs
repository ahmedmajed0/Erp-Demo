namespace Shared.DTOs.Purchase.Supplier.Balance
{
    public class AdjustSupplierBalanceDto
    {
        public Guid SupplierId { get; set; }
        public decimal Amount { get; set; }
    }
}
