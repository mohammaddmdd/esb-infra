using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Hamyari.GetRealCustomerInfo
{
    class RequestModel
    {
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string SerialNumber { get; set; }
    }
}
