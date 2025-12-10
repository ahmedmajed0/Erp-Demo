
using Common.Enumerations.CommonEntities;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.CommonEntities
{
    public class ContactInfoDto : BaseDto
    {
        public Guid ReferenceId { get; set; } //Supplier Id or Customer Id
        public ReferenceType ReferenceType { get; set; }

        /// <summary>
        /// Value - The value (phone number, email, or username)
        /// </summary>
        public string Value { get; set; } = null!;

        /// <summary>
        /// Contact Person Name - The name of the contact person (optional)
        /// Examples: "Li Wei", "Ahmed Hassan", "Mohamed Ahmed"
        /// </summary>
        public string? ContactPersonName { get; set; }

        /// <summary>
        /// Contact Person Title - The job title of the contact person (optional)
        /// Examples: "Export Manager", "Sales Director", "Sales Manager"
        /// </summary>
        public string? ContactPersonTitle { get; set; }

        /// <summary>
        /// Is Default - Is this the default contact?
        /// </summary>
        public bool IsDefault { get; set; }

        public string? Notes { get; set; }
    }
}
