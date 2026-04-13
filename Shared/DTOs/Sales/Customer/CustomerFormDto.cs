using Shared.DTOs.CommonEntities;

namespace Shared.DTOs.Sales.Customer
{
    public class CustomerFormDto
    {
        public CustomerFormDto()
        {
            Customer = new CustomerDto();
            Addreses = new List<AddressDto>();
            Contacts = new List<ContactInfoDto>();
            BankAccounts = new List<BankAccountDto>();
        }
        public CustomerDto Customer { get; set; }
        public List<AddressDto> Addreses { get; set; }
        public List<ContactInfoDto> Contacts { get; set; }
        public List<BankAccountDto> BankAccounts { get; set; }
    }
}

