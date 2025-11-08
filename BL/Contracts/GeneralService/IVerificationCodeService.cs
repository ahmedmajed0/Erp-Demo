using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.GeneralService
{
    public interface IVerificationCodeService
    {
        Task<bool> SendCodeAsync(string mobile);
        bool VerifyCode(string mobile, string code);
        void DeleteCode(string mobile);
    }
}
