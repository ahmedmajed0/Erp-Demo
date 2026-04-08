using Common.Enumerations;
using Domains.Contracts;

namespace Domains.Views.Purchase.Supplier
{
    public class VwSupplierWithBalance : IOrganizationScoped
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }

        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ReferenceCode { get; set; }
        public string? BusinessName { get; set; }
        public string? VATNumber { get; set; }
        public string? WebsiteURL { get; set; }
        public ActivationStatus Status { get; set; }

        public DateTime CreatedDateUtc { get; set; }
        public bool IsDeleted { get; set; }

        public decimal Balance { get; set; }
    }
}
