using Shared.DTOs.Customer;
using Shared.DTOs.Customer.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Customer
{
    public interface IVwCustomersWithBalanceService
    {
        Task<PaginatedDataModel<VwCustomersWithBalanceDto>> GetPageAsync(CustomerSearchDto searchModel);
        Task<VwCustomersWithBalanceDto> FindByCustomerIdAsync(Guid customerId);
    }
}
