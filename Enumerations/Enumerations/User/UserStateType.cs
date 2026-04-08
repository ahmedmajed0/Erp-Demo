using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.User
{
    // Pending Activation
    //The user has created an account but hasn't paid the subscription  yet.
    //Active
    //The user has activated the account and has full access.
    //Banned(Withdrawals Disabled)
    //The user is banned and cannot withdraw funds.
    //Restricted(Wallet Access Disabled)
    //The user is restricted and cannot view or access their wallet.
    //Deleted
    //The user's account has been deleted.
    public enum UserStateType 
    {
        Active = 1,
        Pending_Activation = 2,
        Banned = 3,
        Restricted = 4,
        Deleted = 5 
    }
}
