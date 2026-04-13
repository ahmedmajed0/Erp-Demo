using Common.Enumerations;
using Shared.GeneralModels.SearchCriteriaModels;
using System;

namespace Shared.DTOs.Sales.Search
{
    public class CustomerSearchDto : BaseSearchCriteriaModel
    {
        public string? Name { get; set; } = "";
        public string? ReferenceCode { get; set; } = "";
        public ActivationStatus? Status { get; set; }
    }
}
