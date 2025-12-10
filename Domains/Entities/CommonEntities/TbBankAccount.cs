using Common.Enumerations.CommonEntities;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.CommonEntities
{
    public class TbBankAccount : BaseEntity
    {
        public Guid ReferenceId { get; set; }     //Supplier Id or Customer Id
        public ReferenceType ReferenceType { get; set; }
        public string BankName { get; set; } = null!;
        public string AccountName { get; set; } = null!;
        public string IBAN { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
        public string? SWIFT { get; set; }
        public string? BankAddress { get; set; }
        public string? AdditionalDetails { get; set; }
        /// <summary>
        /// Is Default - Is this the default contact?
        /// </summary>
        public bool IsDefault { get; set; }


        // Relations
        public virtual TbSupplier? Supplier { get; set; }
    }
}
