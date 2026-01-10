using BL.Contracts.Services.Base;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.SupplierPaymentVoucher;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.CustomerPaymentVoucher
{
    public interface ICustomerPaymentVoucherService : IBaseService<TbCustomerPaymentVoucher, CustomerPaymentVoucherDto>
    {
        new Task<OperationResult> CreateAsync(CustomerPaymentVoucherDto dto);
        Task<string> GenerateNextReferenceCodeAsync(string? customPrefix = null);
    }
}
