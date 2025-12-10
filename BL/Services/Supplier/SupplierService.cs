using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Supplier;
using BL.Services.Base;
using Common.Enumerations.CommonEntities;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.CommonEntities;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Product;
using Domains.Entities.Supplier;
using Resources;
using Serilog;
using Shared.DTOs.CommonEntities;
using Shared.DTOs.Product;
using Shared.DTOs.Supplier;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Supplier
{
    public class SupplierService : BaseService<TbSupplier, SupplierDto>, ISupplierService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;

        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork)
            : base(unitOfWork.TableRepository<TbSupplier>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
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
            if(id == Guid.Empty || id == null)
                throw new ArgumentNullException(nameof(id));
            try
            {
                SupplierFormDto supplierFormDto = new SupplierFormDto();

                var supplier = await _unitOfWork.TableRepository<TbSupplier>().FindAsync(a => a.Id == id);
                supplierFormDto.Supplier.ReferenceCode = await GenerateNextReferenceCodeAsync();
                supplierFormDto.Supplier = _mapper.MapModel<TbSupplier, SupplierDto>(supplier);

                var contacts = await _unitOfWork.TableRepository<TbContactInfo>().GetAsync(a => a.ReferenceId == id && a.ReferenceType == ReferenceType.Supplier);
                supplierFormDto.Contacts = _mapper.MapList<TbContactInfo, ContactInfoDto>(contacts).ToList();

                var addreses = await _unitOfWork.TableRepository<TbAddress>().GetAsync(a => a.ReferenceId == id && a.ReferenceType == ReferenceType.Supplier);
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

                if(dto.Contacts != null && dto.Contacts.Any())
                {
                    foreach (var contact in dto.Contacts)
                    {
                        contact.ReferenceId = supplierResult.Id;
                        contact.ReferenceType = ReferenceType.Supplier;
                    }

                    var contactEntities = _mapper.MapList<ContactInfoDto, TbContactInfo>(dto.Contacts);
                    await _unitOfWork.TableRepository<TbContactInfo>().AddRangeAsync(contactEntities);
                }

                if(dto.Addreses != null && dto.Addreses.Any())
                {
                    foreach (var address in dto.Addreses)
                    {
                        address.ReferenceId = supplierResult.Id;
                        address.ReferenceType = ReferenceType.Supplier;
                    }

                    var addressEntities = _mapper.MapList<AddressDto, TbAddress>(dto.Addreses);
                    await _unitOfWork.TableRepository<TbAddress>().AddRangeAsync(addressEntities);
                }

                if(dto.BankAccounts != null && dto.BankAccounts.Any())
                {
                    foreach (var bankAccount in dto.BankAccounts)
                    {
                        bankAccount.ReferenceId = supplierResult.Id;
                        bankAccount.ReferenceType = ReferenceType.Supplier;
                    }

                    var bankAccountEntities = _mapper.MapList<BankAccountDto, TbBankAccount>(dto.BankAccounts);
                    await _unitOfWork.TableRepository<TbBankAccount>().AddRangeAsync(bankAccountEntities);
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
        private async Task SyncContacts(Guid supplierId, List<ContactInfoDto> newItems)
        {
            var repo = _unitOfWork.TableRepository<TbContactInfo>();

            // 1) Get old items
            var oldItems = (await repo.GetAsync(x => x.ReferenceId == supplierId)).ToList();

            // 2) New items that have no Id → Insert
            var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.ReferenceId = supplierId;
                item.ReferenceType = ReferenceType.Supplier;
                var entity = _mapper.MapModel<ContactInfoDto, TbContactInfo>(item);
                await repo.CreateAsync(entity);
            }

            // 3) Edited items → Update
            var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList(); 
            foreach (var item in updatedOnes)
            {
                var oldEntity = oldItems.FirstOrDefault(x => x.Id == item.Id);
                if (oldEntity != null)
                {
                    var entity = _mapper.MapModel<ContactInfoDto, TbContactInfo>(item);
                    await repo.UpdateAsync(entity);
                }
            }

            // 4) Deleted items → Remove
            var deletedOnes = oldItems
                .Where(x => !newItems.Any(n => n.Id == x.Id))
                .ToList();

            foreach (var del in deletedOnes)
                await repo.DeleteAsync(del.Id);
        }
        private async Task SyncAddresses(Guid supplierId, List<AddressDto> newItems)
        {
            var repo = _unitOfWork.TableRepository<TbAddress>();

            // 1) Get old items
            var oldItems = (await repo.GetAsync(x => x.ReferenceId == supplierId)).ToList();

            // 2) New items → Insert
            var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.ReferenceId = supplierId;
                item.ReferenceType = ReferenceType.Supplier;

                var entity = _mapper.MapModel<AddressDto, TbAddress>(item);
                await repo.CreateAsync(entity);
            }

            // 3) Updated items → Update
            var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
            foreach (var item in updatedOnes)
            {
                var oldEntity = oldItems.FirstOrDefault(x => x.Id == item.Id);
                if (oldEntity != null)
                {
                    var entity = _mapper.MapModel<AddressDto, TbAddress>(item);
                    await repo.UpdateAsync(entity);
                }
            }

            // 4) Deleted items → Remove
            var deletedOnes = oldItems
                .Where(x => !newItems.Any(n => n.Id == x.Id))
                .ToList();

            foreach (var del in deletedOnes)
                await repo.DeleteAsync(del.Id);
        }
        private async Task SyncBankAccounts(Guid supplierId, List<BankAccountDto> newItems)
        {
            var repo = _unitOfWork.TableRepository<TbBankAccount>();

            // 1) Get old items
            var oldItems = (await repo.GetAsync(x => x.ReferenceId == supplierId)).ToList();

            // 2) New items → Insert
            var newOnes = newItems.Where(x => x.Id == Guid.Empty).ToList();
            foreach (var item in newOnes)
            {
                item.ReferenceId = supplierId;
                item.ReferenceType = ReferenceType.Supplier;

                var entity = _mapper.MapModel<BankAccountDto, TbBankAccount>(item);
                await repo.CreateAsync(entity);
            }

            // 3) Updated items → Update
            var updatedOnes = newItems.Where(x => x.Id != Guid.Empty).ToList();
            foreach (var item in updatedOnes)
            {
                var oldEntity = oldItems.FirstOrDefault(x => x.Id == item.Id);
                if (oldEntity != null)
                {
                    var entity = _mapper.MapModel<BankAccountDto, TbBankAccount>(item);
                    await repo.UpdateAsync(entity);
                }
            }

            // 4) Deleted items → Remove
            var deletedOnes = oldItems
                .Where(x => !newItems.Any(n => n.Id == x.Id))
                .ToList();

            foreach (var del in deletedOnes)
                await repo.DeleteAsync(del.Id);
        }

    }
}
