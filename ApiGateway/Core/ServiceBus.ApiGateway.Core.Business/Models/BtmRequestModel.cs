using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public abstract class BtmRequestModel : IBtmRequest
    {
        public string RequestId { get; set; }
        public string RequestUrl { get; set; }
        public int ClientId { get; set; }
        public int RequestTimeOut { get; set; }
    }
}
