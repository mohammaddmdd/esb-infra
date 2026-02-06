using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.InquiraySatnawithTransactionId
{
    public class RequestModel
    {
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string UserReferenceNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerNumber { get; set; }

    }
} 