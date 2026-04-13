using Domains.Entities.Base;
using Domains.Entities.Sales.Customer;

namespace Domains.Entities.CommonEntities
{
    public class TbContactInfo : BaseEntity
    {
        public Guid? CustomerId { get; set; }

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

        // Relations
        public virtual TbCustomer? Customer { get; set; }

    }
}
