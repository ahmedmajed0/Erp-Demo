using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.SupplierPaymentVoucher;
using Domains.Entities.Tax;
using Shared.DTOs.SupplierPaymentVoucher;
using Shared.DTOs.Tax;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.SupplierPaymentVoucher
{
    public interface ISupplierPaymentVoucherService : IBaseService<TbSupplierPaymentVoucher, SupplierPaymentVoucherDto>
    {
        new Task<OperationResult> CreateAsync(SupplierPaymentVoucherDto dto);
        Task<string> GenerateNextReferenceCodeAsync(string? customPrefix = null);
    }
}
