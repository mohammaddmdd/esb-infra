using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.VerifyPaya
{
    public class VerifyPayaRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId  { get; set; }

        //public string RefNumber { get; set; }
        public bool IsAsync { get; set; } = true;
        public bool OtherDBChecked { get; set; }

	}
}
