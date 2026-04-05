using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.SupplierPayments;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Purchase.SupplierPayment
{
    public interface IVwSupplierPaymentService
    {
        Task<PaginatedDataModel<VwSupplierPaymentDto>> GetPageAsync(SupplierPaymentSearchDto searchModel);
    }
}
