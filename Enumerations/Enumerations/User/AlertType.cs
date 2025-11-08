using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.User
{
    public enum AlertType
    {
        None,           // Default value when there's no specific alert
        NotVerified,    // Account is not verified
        ValidationError
    }
}
