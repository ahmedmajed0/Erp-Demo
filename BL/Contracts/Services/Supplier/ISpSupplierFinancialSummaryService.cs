using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Supplier
{
    public interface ISpSupplierFinancialSummaryService
    {
        Task<SpSupplierFinancialSummaryDto> FindBySupplierIdAsync(Guid supplierId);
    }
}
