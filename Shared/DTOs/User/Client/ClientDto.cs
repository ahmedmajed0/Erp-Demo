using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.User.Client
{
    public class ClientDto : BaseDto
    {
        public string? SponsorId { get; set; } // it will has value if this client comes from another client invite link

        //Relationships
        public string ApplicationUserId { get; set; } = null!;
    }
}
