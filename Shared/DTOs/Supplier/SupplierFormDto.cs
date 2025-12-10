using Shared.DTOs.CommonEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Supplier
{
    public class SupplierFormDto
    {
        public SupplierFormDto()
        {
            Supplier = new SupplierDto();
            Addreses = new List<AddressDto>();
            Contacts = new List<ContactInfoDto>();
            BankAccounts = new List<BankAccountDto>();
        }
        public SupplierDto Supplier { get; set; }
        public List<AddressDto> Addreses { get; set; }
        public List<ContactInfoDto> Contacts { get; set; }
        public List<BankAccountDto> BankAccounts { get; set; }
    }
}
