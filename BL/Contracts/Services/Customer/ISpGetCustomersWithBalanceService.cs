using DAL.Models;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Shared.DTOs.Customer.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Customer
{
    public interface ISpGetCustomersWithBalanceService
    {
        Task<PaginatedDataModel<SpGetCustomersWithBalanceDto>> GetPageAsync(CustomerSearchDto searchModel, Guid organizationId);
    }
}
