using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.SupplierPayment;
using Shared.DTOs.Purchase.SupplierPayments;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.SupplierPayment
{
    public interface ISupplierPaymentService : IBaseService<TbSupplierPayment, SupplierPaymentDto>
    {
        new Task<OperationResult> CreateAsync(SupplierPaymentDto dto);
    }
}
