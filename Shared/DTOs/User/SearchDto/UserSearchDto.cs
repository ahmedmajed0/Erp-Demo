using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.User.SearchDto
{
    public class UserSearchDto : BaseSearchCriteriaModel
    {
        public string? FirstName { get; set; } = "";
        public string? LastName { get; set; } = "";
        public string? Email { get; set; } = "";
        public string? Phone { get; set; } = "";
    }
}
