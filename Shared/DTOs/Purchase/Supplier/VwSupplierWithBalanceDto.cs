using Common.Enumerations;
using Common.Extensions;

namespace Shared.DTOs.Purchase.Supplier
{
    public class VwSupplierWithBalanceDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ReferenceCode { get; set; }
        public string? BusinessName { get; set; }
        public string? VATNumber { get; set; }
        public string? WebsiteURL { get; set; }
        public ActivationStatus Status { get; set; }

        public decimal Balance { get; set; }

        //  Formatted Properties 
        public string StatusText => Status.GetLocalizedName();
    }
}
