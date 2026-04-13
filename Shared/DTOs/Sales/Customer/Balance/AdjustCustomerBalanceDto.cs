namespace Shared.DTOs.Sales.Customer.Balance
{
    public class AdjustCustomerBalanceDto
    {
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
    }
}
