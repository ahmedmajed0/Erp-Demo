using Shared.DTOs.Accounting.OpeningBalance.Account;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.Accounting.OpeningBalance.Product;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Accounting.OpeningBalance
{
    public interface IOpeningBalanceService
    {
        Task<OperationResult> AddCustomersOpeningBalancesEntryAsync(CustomerOpeningBalancesRequestDto dto);
        Task<OperationResult> AddSuppliersOpeningBalancesEntryAsync(SupplierOpeningBalancesRequestDto dto);
        Task<OperationResult> AddProductsOpeningBalancesAsync(ProductOpeningBalancesRequestDto dto);
        Task<OperationResult> AddAccountsOpeningBalancesAsync(AccountOpeningBalancesRequestDto dto);
    }
}
