using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Permissions
{
    // Standard operations as an enum instead of static class
    public enum StandardOperations
    {
        View,
        Save, // Combines Create+Update
        Delete,
        Approve,
    }
}
