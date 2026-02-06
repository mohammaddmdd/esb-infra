using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class JException : JsonSerializationException
    {
        public List<ErrorItem> ErrorItems { get; set; }
        public JException(string message, List<ErrorItem> errorItems) : base(message)
        {
            ErrorItems = errorItems;
        }
    }
}
