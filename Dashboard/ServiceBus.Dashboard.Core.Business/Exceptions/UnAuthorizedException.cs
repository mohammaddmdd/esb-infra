using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Exceptions
{
    public class UnAuthorizedException : Exception
    {
        public bool IsForbiden { get; set; }
        public UnAuthorizedException(string message, string userMessage, bool isForbiden) : base(message)
        {
            UserMessage = userMessage;
            IsForbiden = isForbiden;
        }
        public string UserMessage { get; }
    }
}
