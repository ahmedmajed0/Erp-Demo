using Common.Enumerations.CommonEntities;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.CommonEntities
{
    public class AddressDto : BaseDto
    {
        public Guid ReferenceId { get; set; }
        public ReferenceType ReferenceType { get; set; } //Supplier Id or Customer Id
        public string StreetName { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? District { get; set; }
        public string? PostalCode { get; set; }
        public string? BuildingNumber { get; set; }
        /// <summary>
        /// Is Default - Is this the default contact?
        /// </summary>
        public bool IsDefault { get; set; }
    }
}
