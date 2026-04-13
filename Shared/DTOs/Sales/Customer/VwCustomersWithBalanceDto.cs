using Common.Enumerations;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.Customer
{
    public class VwCustomersWithBalanceDto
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
        public bool IsBusinessCustomer { get; set; }

        public DateTime CreatedDateUtc { get; set; }
        public ActivationStatus Status { get; set; }

        public decimal Balance { get; set; }

        //  Formatted Properties 
        public string StatusText => Status.GetLocalizedName();
    }
}
