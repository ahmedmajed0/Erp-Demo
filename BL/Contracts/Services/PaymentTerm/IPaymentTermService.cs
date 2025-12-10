using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Category;
using Domains.Entities.PaymentTerm;
using Shared.DTOs.Category;
using Shared.GeneralModels.SearchCriteriaModels;
using Shared.PaymentTerm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.PaymentTerm
{
    public interface IPaymentTermService : IBaseService<TbPaymentTerm, PaymentTermDto>
    {
    }
}
