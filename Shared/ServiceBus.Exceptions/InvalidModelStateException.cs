using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ServiceBus.Exceptions
{
    public class InvalidModelStateException : Exception
    {
        public InvalidModelStateException(string message,string key, string userMessage)
           : base($"{message}, Key = {key}")
        {
            Key = key;
            UserMessage = userMessage;
        }

        public string Key { get; }
        public string UserMessage { get; }
    }
}