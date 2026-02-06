using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.DeleteCustomerJob.Models
{
    public class RequestModel
    {
        [JsonProperty(Required =Required.Always)]
        public int CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long JobType { get; set; }
    }
}
