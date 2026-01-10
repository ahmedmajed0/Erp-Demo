using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.CustomerPaymentVoucher.SearchDto
{
    public class CustomerPaymentSearchDto : BaseSearchCriteriaModel
    {
        public string? ReferenceCode { get; set; } = "";
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? AccountId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
