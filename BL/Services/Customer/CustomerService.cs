using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Customer;
using BL.Services.Base;
using Common.Enumerations.CommonEntities;
using Common.StaticClasses;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.CommonEntities;
using Domains.Entities.Customer;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.CommonEntities;
using Shared.DTOs.Customer;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Customer
{
    public class CustomerService : BaseService<TbCustomer, CustomerDto>, ICustomerService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IOpeningBalanceService _openingBalanceService;
        private readonly ICustomerBalanceService _customerBalanceService;

        public CustomerService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IOpeningBalanceService openingBalanceService,
            ICustomerBalanceService customerBalanceService)
            : base(unitOfWork.TableRepository<TbCustomer>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _openingBalanceService = openingBalanceService;
            _customerBalanceService = customerBalanceService;
        }

        public async Task<OperationResult> SaveAsync(CustomerFormDto dto)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            try
            {
                if (dto.Customer.Id == Guid.Empty || dto.Customer.Id == null)
                {
                    return await CreateAsync(dto);
                }
                else
                {
                    return await UpdateAsync(dto);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in SaveAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult("An error occurred while saving the customer.");
            }
        }

        public async Task<CustomerFormDto> FindWithDetailsAsync(Guid id)
        {
            if (id == Guid.Empty || id == null)
                throw new ArgumentNullException(nameof(id));
            try
            {
                CustomerFormDto customerFormDto = new CustomerFormDto();

                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindAsync(a => a.Id == id);
                customerFormDto.Customer.ReferenceCode = await GenerateNextReferenceCodeAsync();
                customerFormDto.Customer = _mapper.MapModel<TbCustomer, CustomerDto>(customer);

                var contacts = await _unitOfWork.TableRepository<TbContactInfo>().GetAsync(a => a.CustomerId == id);
                customerFormDto.Contacts = _mapper.MapList<TbContactInfo, ContactInfoDto>(contacts).ToList();

                var addreses = await _unitOfWork.TableRepository<TbAddress>().GetAsync(a => a.CustomerId == id);
                customerFormDto.Addreses = _mapper.MapList<TbAddress, AddressDto>(addreses).ToList();

                var bankAccounts = await _unitOfWork.TableRepository<TbBankAccount>().GetAsync(a => a.ReferenceId == id && a.ReferenceType == ReferenceType.Customer);
                customerFormDto.BankAccounts = _mapper.MapList<TbBankAccount, BankAccountDto>(bankAccounts).ToList();

                return customerFormDto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error in customer FindWithDetailsAsync for customerId {id}");
                throw;
            }
        }

        private async Task<OperationResult> CreateAsync(CustomerFormDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var customerEntity = _mapper.MapModel<CustomerDto, TbCustomer>(dto.Customer);
                customerEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();
                var customerResult = await _unitOfWork.TableRepository<TbCustomer>().CreateAsync(customerEntity);

                if (dto.Contacts != null && dto.Contacts.Any())
                {
                    foreach (var contact in dto.Contacts)
                        contact.CustomerId = customerResult.Id;

                    var contactEntities = _mapper.MapList<ContactInfoDto, TbContactInfo>(dto.Contacts);
                    await _unitOfWork.TableRepository<TbContactInfo>().AddRangeAsync(contactEntities);
                }

                if (dto.Addreses != null && dto.Addreses.Any())
                {
                    foreach (var address in dto.Addreses)
                        address.CustomerId = customerResult.Id;

                    var addressEntities = _mapper.MapList<AddressDto, TbAddress>(dto.Addreses);
                    await _unitOfWork.TableRepository<TbAddress>().AddRangeAsync(addressEntities);
                }

                if (dto.BankAccounts != null && dto.BankAccounts.Any())
                {
                    foreach (var bankAccount in dto.BankAccounts)
                    {
                        bankAccount.ReferenceId = customerResult.Id;
                        bankAccount.ReferenceType = ReferenceType.Supplier;
                    }

                    var bankAccountEntities = _mapper.MapList<BankAccountDto, TbBankAccount>(dto.BankAccounts);
                    await _unitOfWork.TableRepository<TbBankAccount>().AddRangeAsync(bankAccountEntities);
                }

                // ===== 5. إنشاء Customer Balance Record (Empty) =====
                var initialBalanceResult = await _customerBalanceService.CreateInitialBalanceRecordAsync(customerResult.Id);

                if (!initialBalanceResult.Success)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult("Failed to create customer balance record");
                }

                // ===== 6. إضافة Opening Balance (لو موجود) =====

                //Create the customer balance record

                if (dto.Customer.OpeningBalance != 0)
                {
                    CustomerOpeningBalancesRequestDto request = new CustomerOpeningBalancesRequestDto
                    {
                        TransactionDate = DateTime.Now,
                        Items = new List<CustomerOpeningBalanceDto>
                    {
                        new CustomerOpeningBalanceDto
                        {
                            CustomerId = customerResult.Id,
                            Amount = dto.Customer.OpeningBalance
                        }
                    }
                    };
                    var openingBalanceResult = await _openingBalanceService.AddCustomersOpeningBalancesEntryAsync(request);
                    if (!openingBalanceResult.Success)
                    {
                        _unitOfWork.Rollback();
                        return OperationResult.FailureResult(openingBalanceResult.Message);
                    }
                }


                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in customer CreateAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult(NotifiAndAlertsResources.SaveFailed);
            }
        }

        private async Task<OperationResult> UpdateAsync(CustomerFormDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var customerEntity = _mapper.MapModel<CustomerDto, TbCustomer>(dto.Customer);
                var customerResult = await _unitOfWork.TableRepository<TbCustomer>().UpdateAsync(customerEntity);

                await SyncContacts(customerResult.Id, dto.Contacts);
                await SyncAddresses(customerResult.Id, dto.Addreses);
                await SyncBankAccounts(customerResult.Id, dto.BankAccounts);


                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in customer UpdateAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult(NotifiAndAlertsResources.SaveFailed);
            }
        }



        //Heloer Methods
        public async Task<string> GenerateNextReferenceCodeAsync()
        {
            var prefix = $"{ReferenceCodePrefixes.Customer}{ReferenceCodePrefixes.Separator}";

            var existing = (await _unitOfWork.Repository<TbCustomer>()
                .GetAsync(a => a.ReferenceCode.StartsWith(prefix)))
                .OrderByDescending(t => t.CreatedDateUtc)
                .FirstOrDefault();

            int nextNumber = 1;
            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
            {
                var parts = existing.ReferenceCode.Split(ReferenceCodePrefixes.Separator);
                if (parts.Length >= 2 && int.TryParse(parts.Last(), out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"{ReferenceCodePrefixes.Customer}{ReferenceCodePrefixes.Separator}{nextNumber:D4}";
        }
        private async Task SyncContacts(Guid customerId, List<ContactInfoDto> newContacts)
        {
            var repo = _unitOfWork.TableRepository<TbContactInfo>();

            // 1) Get old items
            var oldContacts = (await repo.GetAsync(x => x.CustomerId == customerId)).ToList();

            // 2) New items that have no Id → Insert
            var newOnes = newContacts.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.CustomerId = customerId;
                var entity = _mapper.MapModel<ContactInfoDto, TbContactInfo>(item);
                await repo.CreateAsync(entity);
            }

            // 3) Edited items → Update
            var updatedOnes = newContacts.Where(x => x.Id != Guid.Empty).ToList();
            foreach (var item in updatedOnes)
            {
                var oldEntity = oldContacts.FirstOrDefault(x => x.Id == item.Id);
                if (oldEntity != null)
                {
                    var entity = _mapper.MapModel<ContactInfoDto, TbContactInfo>(item);
                    await repo.UpdateAsync(entity);
                }
            }

            // 4) Deleted items → Remove
            var deletedOnes = oldContacts
                .Where(x => !newContacts.Any(n => n.Id == x.Id))
                .ToList();

            foreach (var del in deletedOnes)
                await repo.DeleteAsync(del.Id);
        }
        private async Task SyncAddresses(Guid customerId, List<AddressDto> newAddresses)
        {
            var repo = _unitOfWork.TableRepository<TbAddress>();

            // 1) Get old items
            var oldAddress = (await repo.GetAsync(x => x.CustomerId == customerId)).ToList();

            // 2) New items → Insert
            var newOnes = newAddresses.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.CustomerId = customerId;

                var entity = _mapper.MapModel<AddressDto, TbAddress>(item);
                await repo.CreateAsync(entity);
            }

            // 3) Updated items → Update
            var updatedOnes = newAddresses.Where(x => x.Id != Guid.Empty).ToList();
            foreach (var item in updatedOnes)
            {
                var oldEntity = oldAddress.FirstOrDefault(x => x.Id == item.Id);
                if (oldEntity != null)
                {
                    var entity = _mapper.MapModel<AddressDto, TbAddress>(item);
                    await repo.UpdateAsync(entity);
                }
            }

            // 4) Deleted items → Remove
            var deletedOnes = oldAddress
                .Where(x => !newAddresses.Any(n => n.Id == x.Id))
                .ToList();

            foreach (var del in deletedOnes)
                await repo.DeleteAsync(del.Id);
        }
        private async Task SyncBankAccounts(Guid customerId, List<BankAccountDto> newBankAccounts)
        {
            var repo = _unitOfWork.TableRepository<TbBankAccount>();

            // 1) Get old items
            var oldBankAccounts = (await repo.GetAsync(x => x.ReferenceId == customerId)).ToList();

            // 2) New items → Insert
            var newOnes = newBankAccounts.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.ReferenceId = customerId;
                item.ReferenceType = ReferenceType.Customer;

                var entity = _mapper.MapModel<BankAccountDto, TbBankAccount>(item);
                await repo.CreateAsync(entity);
            }

            // 3) Updated items → Update
            var updatedOnes = newBankAccounts.Where(x => x.Id != Guid.Empty).ToList();
            foreach (var item in updatedOnes)
            {
                var oldEntity = oldBankAccounts.FirstOrDefault(x => x.Id == item.Id);
                if (oldEntity != null)
                {
                    var entity = _mapper.MapModel<BankAccountDto, TbBankAccount>(item);
                    await repo.UpdateAsync(entity);
                }
            }

            // 4) Deleted items → Remove
            var deletedOnes = oldBankAccounts
                .Where(x => !newBankAccounts.Any(n => n.Id == x.Id))
                .ToList();

            foreach (var del in deletedOnes)
                await repo.DeleteAsync(del.Id);
        }

    }
}
