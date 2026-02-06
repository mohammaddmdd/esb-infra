using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.RemoveCustomerAddress
{
   public class RequestModel
    {
        public string PostalCode { get; set; }
        [JsonProperty(Required =Required.Always)]
        public long CustomerNumber { get; set; }
    }
}
