using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Sales.Customer;
using BL.Services.Base;
using Common.Enumerations;
using Common.Enumerations.ReferenceCodeCounter;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Sales.Customer;
using Resources;
using Serilog;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.Sales.Customer;
using Shared.GeneralModels.ResultModels;

namespace BL.Services.Sales.Customer
{
    public class CustomerService : BaseService<TbCustomer, CustomerDto>, ICustomerService
    {
        private readonly ILogger _logger;
        private readonly IBaseMapper _mapper;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IOpeningBalanceService _openingBalanceService;
        private readonly ICustomerBalanceService _customerBalanceService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public CustomerService(
            ILogger logger,
            IBaseMapper mapper,
            IUnitOfWork unitOfWork,
            IOpeningBalanceService openingBalanceService,
            ICustomerBalanceService customerBalanceService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(unitOfWork.TableRepository<TbCustomer>(), mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _openingBalanceService = openingBalanceService;
            _customerBalanceService = customerBalanceService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }


        public async new Task<CustomerDto> FindByIdAsync(Guid id)
        {
            try
            {
                var entity = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(id);
                var dto = _mapper.MapModel<TbCustomer, CustomerDto>(entity);

                var supplierBalance = await _unitOfWork.TableRepository<TbCustomerBalance>().FindAsyncNoTracking(a => a.CustomerId == id);
                dto.OpeningBalance = supplierBalance != null ? supplierBalance.OpeningBalance : 0;
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error in customerId FindByIdAsync id {id}");
                return null;
            }
        }

        public new async Task<OperationResult> SaveAsync(CustomerDto dto)
        {
            // Validate input
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            try
            {
                if (dto.Id == Guid.Empty)
                    return await CreateAsync(dto);
                else
                    return await UpdateAsync(dto);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in SaveAsync");
                return OperationResult.FailureResult("An error occurred while saving the customer.");
            }
        }

        public async Task<OperationResult> ChangeActivationStatusAsync(Guid customerId, ActivationStatus status)
        {
            try
            {
                var customer = await _unitOfWork.TableRepository<TbCustomer>().FindByIdAsync(customerId);
                if (customer == null)
                    return OperationResult.FailureResult(ErpResources.CustomerNotFound);

                customer.Status = status;
                await _unitOfWork.TableRepository<TbCustomer>().UpdateAsync(customer);
                return OperationResult.SuccessResult();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error in ChangeActivationStatusAsync for customerId: {customerId}");
                return OperationResult.FailureResult(ValidationResources.UnexpectedError);
            }
        }

        private new async Task<OperationResult> CreateAsync(CustomerDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var customerEntity = _mapper.MapModel<CustomerDto, TbCustomer>(dto);
                customerEntity.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.Customer);
                var customerResult = await _unitOfWork.TableRepository<TbCustomer>().CreateAsync(customerEntity);


                //Create the customer balance record   

                if (dto.OpeningBalance != 0)
                {
                    CustomerOpeningBalancesRequestDto request = new CustomerOpeningBalancesRequestDto
                    {
                        TransactionDate = DateTime.Now,
                        Items = new List<CustomerOpeningBalanceDto>
                        {
                            new CustomerOpeningBalanceDto
                            {
                                CustomerId = customerResult.Id,
                                Amount = dto.OpeningBalance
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
                else
                    await _customerBalanceService.CreateInitialBalanceRecordAsync(customerResult.Id);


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

        private new async Task<OperationResult> UpdateAsync(CustomerDto dto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var customerEntity = _mapper.MapModel<CustomerDto, TbCustomer>(dto);
                var customerResult = await _unitOfWork.TableRepository<TbCustomer>().UpdateAsync(customerEntity);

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
    }
}
