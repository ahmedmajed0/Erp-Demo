using Shared.GeneralModels.SearchCriteriaModels;
using System;

namespace Shared.DTOs.Customer.SearchDto
{
    public class CustomerSearchDto : BaseSearchCriteriaModel
    {
        public Guid OrganizationId { get; set; }
        public bool? OverdueOnly { get; set; }
    }
}
