using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BTM.EdghamTransactionReport
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public DateTime FromDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime ToDateTime { get; set; }
        public int ClientId { get; set; }
    }
}
