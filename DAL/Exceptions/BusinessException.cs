using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Exceptions
{
    public class BusinessException : Exception
    {
        public string UserMessage { get; }

        public BusinessException(string userMessage) : base(userMessage)
        {
            UserMessage = userMessage;
        }

        public BusinessException(string userMessage, Exception innerException) : base(userMessage, innerException)
        {
            UserMessage = userMessage;
        }
    }
}
