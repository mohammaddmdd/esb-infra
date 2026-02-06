using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Core.DepositInquiryReceive
{
    public class RequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Iban { get; set; }

        public string PaymentCode { get; set; }

        public string CodeType { get; set; }

        public List<string> InquiryList { get; set; }
    }
}
