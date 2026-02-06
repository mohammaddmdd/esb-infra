using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Exceptions
{
    public class RedisException:Exception
    {
        public RedisException(string userMessage)
           : base($"UserMessage = {userMessage}")
        {
        }
        public RedisException(string message, string Key, string userMessage)
            : base($"{message}, Key = {Key}, UserMessage = {userMessage}")
        {           
        }
        
    }
}
