using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    public class ProxyReverseTransaction:TransactionObject
    {
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public string RequestUrl { get; set; }
        public string ProxyZone { get; set; }
    }
}
