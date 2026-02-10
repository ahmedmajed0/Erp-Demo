using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Supplier;
using BL.Services.Base;
using Common.Enumerations.CommonEntities;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.CommonEntities;
using Domains.Entities.Supplier;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;
using Shared.DTOs.CommonEntities;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Supplier
{
    public class SupplierService : BaseService<TbSupplier, SupplierDto>, ISupplierService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IOpeningBalanceService _openingBalanceService;
        private readonly ISupplierBalanceService _supplierBalanceService;

        public SupplierService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IOpeningBalanceService openingBalanceService,
            ISupplierBalanceService supplierBalanceService)
            : base(unitOfWork.TableRepository<TbSupplier>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _openingBalanceService = openingBalanceService;
            _supplierBalanceService = supplierBalanceService;
        }

        public async Task<OperationResult> SaveAsync(SupplierFormDto dto)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            try
            {
                if (dto.Supplier.Id == Guid.Empty || dto.Supplier.Id == null)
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
                return OperationResult.FailureResult("An error occurred while saving the supplier.");
            }
        }

        public async Task<SupplierFormDto> FindWithDetailsAsync(Guid id)
        {
            if (id == Guid.Empty || id == null)
                throw new ArgumentNullException(nameof(id));
            try
            {
                SupplierFormDto supplierFormDto = new SupplierFormDto();

                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindAsync(a => a.Id == id);
                supplierFormDto.Supplier.ReferenceCode = await GenerateNextReferenceCodeAsync();
                supplierFormDto.Supplier = _mapper.MapModel<TbSupplier, SupplierDto>(supplier);

                var contacts = await _unitOfWork.TableRepository<TbContactInfo>().GetAsync(a => a.SupplierId == id);
                supplierFormDto.Contacts = _mapper.MapList<TbContactInfo, ContactInfoDto>(contacts).ToList();

                var addreses = await _unitOfWork.TableRepository<TbAddress>().GetAsync(a => a.SupplierId == id);
                supplierFormDto.Addreses = _mapper.MapList<TbAddress, AddressDto>(addreses).ToList();

                var bankAccounts = await _unitOfWork.TableRepository<TbBankAccount>().GetAsync(a => a.ReferenceId == id && a.ReferenceType == ReferenceType.Supplier);
                supplierFormDto.BankAccounts = _mapper.MapList<TbBankAccount, BankAccountDto>(bankAccounts).ToList();

                return supplierFormDto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in supplier SaveAsync");
                throw;
            }
        }

        private async Task<OperationResult> CreateAsync(SupplierFormDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var supplierEntity = _mapper.MapModel<SupplierDto, TbSupplier>(dto.Supplier);
                supplierEntity.ReferenceCode = await GenerateNextReferenceCodeAsync();
                var supplierResult = await _unitOfWork.TableRepository<TbSupplier>().CreateAsync(supplierEntity);

                if (dto.Contacts != null && dto.Contacts.Any())
                {
                    foreach (var contact in dto.Contacts)
                        contact.SupplierId = supplierResult.Id;

                    var contactEntities = _mapper.MapList<ContactInfoDto, TbContactInfo>(dto.Contacts);
                    await _unitOfWork.TableRepository<TbContactInfo>().AddRangeAsync(contactEntities);
                }

                if (dto.Addreses != null && dto.Addreses.Any())
                {
                    foreach (var address in dto.Addreses)
                        address.SupplierId = supplierResult.Id;

                    var addressEntities = _mapper.MapList<AddressDto, TbAddress>(dto.Addreses);
                    await _unitOfWork.TableRepository<TbAddress>().AddRangeAsync(addressEntities);
                }

                if (dto.BankAccounts != null && dto.BankAccounts.Any())
                {
                    foreach (var bankAccount in dto.BankAccounts)
                    {
                        bankAccount.ReferenceId = supplierResult.Id;
                        bankAccount.ReferenceType = ReferenceType.Supplier;
                    }

                    var bankAccountEntities = _mapper.MapList<BankAccountDto, TbBankAccount>(dto.BankAccounts);
                    await _unitOfWork.TableRepository<TbBankAccount>().AddRangeAsync(bankAccountEntities);
                }

                // ===== 5. إنشاء Customer Balance Record (Empty) =====
                var initialBalanceResult = await _supplierBalanceService.CreateInitialBalanceRecordAsync(supplierResult.Id);

                if (!initialBalanceResult.Success)
                {
                    _unitOfWork.Rollback();
                    return OperationResult.FailureResult("Failed to create customer balance record");
                }


                //Create the customer balance record

                if (dto.Supplier.OpeningBalance != 0)
                {
                    SupplierOpeningBalancesRequestDto request = new SupplierOpeningBalancesRequestDto
                    {
                        TransactionDate = DateTime.Now,
                        Items = new List<SupplierOpeningBalanceDto>
                    {
                        new SupplierOpeningBalanceDto
                        {
                            SupplierId = supplierResult.Id,
                            Amount = dto.Supplier.OpeningBalance
                        }
                    }
                    };

                    var openingBalanceResult = await _openingBalanceService.AddSuppliersOpeningBalancesEntryAsync(request);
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
                _logger.Error(ex, "Error in supplier SaveAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult(NotifiAndAlertsResources.SaveFailed);
            }
        }

        private async Task<OperationResult> UpdateAsync(SupplierFormDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var supplierEntity = _mapper.MapModel<SupplierDto, TbSupplier>(dto.Supplier);
                var supplierResult = await _unitOfWork.TableRepository<TbSupplier>().UpdateAsync(supplierEntity);

                await SyncContacts(supplierResult.Id, dto.Contacts);
                await SyncAddresses(supplierResult.Id, dto.Addreses);
                await SyncBankAccounts(supplierResult.Id, dto.BankAccounts);


                await _unitOfWork.CommitAsync();

                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in supplier SaveAsync");
                _unitOfWork.Rollback();
                return OperationResult.FailureResult(NotifiAndAlertsResources.SaveFailed);
            }
        }



        //Heloer Methods
        private async Task<string> GenerateNextReferenceCodeAsync()
        {
            // YY two digits
            var prefix = $"SUP-";

            // Get last reference for this year
            var existing = (await _unitOfWork.TableRepository<TbSupplier>()
                .GetAsync(a => a.IsDeleted == false && a.ReferenceCode.StartsWith(prefix)))
                .OrderByDescending(t => t.CreatedDateUtc)
                .FirstOrDefault();


            int nextNumber = 1;
            if (existing != null && !string.IsNullOrWhiteSpace(existing.ReferenceCode))
            {
                var parts = existing.ReferenceCode.Split('-');
                if (parts.Length >= 3 && int.TryParse(parts.Last(), out int parsed))
                {
                    nextNumber = parsed + 1;
                }
            }

            return $"SUP-{nextNumber:D4}"; //  SUP0001
        }
        private async Task SyncContacts(Guid supplierId, List<ContactInfoDto> newContacts)
        {
            var repo = _unitOfWork.TableRepository<TbContactInfo>();

            // 1) Get old items
            var oldContacts = (await repo.GetAsync(x => x.SupplierId == supplierId)).ToList();

            // 2) New items that have no Id → Insert
            var newOnes = newContacts.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.SupplierId = supplierId;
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
        private async Task SyncAddresses(Guid supplierId, List<AddressDto> newAddresses)
        {
            var repo = _unitOfWork.TableRepository<TbAddress>();

            // 1) Get old items
            var oldAddress = (await repo.GetAsync(x => x.SupplierId == supplierId)).ToList();

            // 2) New items → Insert
            var newOnes = newAddresses.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.SupplierId = supplierId;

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
        private async Task SyncBankAccounts(Guid supplierId, List<BankAccountDto> newBankAccounts)
        {
            var repo = _unitOfWork.TableRepository<TbBankAccount>();

            // 1) Get old items
            var oldBankAccounts = (await repo.GetAsync(x => x.ReferenceId == supplierId)).ToList();

            // 2) New items → Insert
            var newOnes = newBankAccounts.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.ReferenceId = supplierId;
                item.ReferenceType = ReferenceType.Supplier;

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
