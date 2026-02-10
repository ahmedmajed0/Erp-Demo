using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.CustomerPaymentVoucher.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.CustomerPaymentVoucher
{
    public interface IVwCustomerPaymentService
    {
        Task<PaginatedDataModel<VwCustomerPaymentDto>> GetPageAsync(CustomerPaymentSearchDto searchModel);
    }
}
