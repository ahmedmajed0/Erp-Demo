namespace Shared.DTOs.Accounting.OpeningBalance.Account
{
    public class AccountOpeningBalancesRequestDto
    {
        public Guid OpeningBalanceEquityAccountId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = null!;
        public List<AccountOpeningBalanceDto> Items { get; set; } = new();
    }
}
