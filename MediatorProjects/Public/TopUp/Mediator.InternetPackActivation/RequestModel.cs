using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.InternetPackActivation
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string DestinationMsisdn { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string TransactionAmount { get; set; }
        public string ChannelName { get; set; }
        public string ChannelId { get; set; }
        public string OfferId { get; set; }
        public string AutoRenewalFlag { get; set; }

    }

}
