using Shared.DTOs.Sales.Customer;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Sales.Customer
{
    public interface ICustomerBalanceQueryService
    {
        Task<PaginatedDataModel<VwCustomersWithBalanceDto>> GetPageAsync(CustomerSearchDto searchModel);
        Task<VwCustomersWithBalanceDto> GetCustomerWithBalanceByIdAsync(Guid customerId);

        Task<SpGetCustomerFinancialSummaryDto> GetFinancialSummaryAsync(Guid customerId);
    }
}
