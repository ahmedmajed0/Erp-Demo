namespace Shared.DTOs.Accounting.OpeningBalance.Supplier
{
    public class SupplierOpeningBalancesRequestDto
    {
        public Guid OpeningBalanceAccountId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = null!;
        public List<SupplierOpeningBalanceDto> Items { get; set; } = new();
    }
}
