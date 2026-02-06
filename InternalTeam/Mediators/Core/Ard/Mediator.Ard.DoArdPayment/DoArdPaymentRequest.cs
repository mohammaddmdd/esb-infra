using System;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ard.DoArdPayment
{
    public class DoArdPaymentRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TokenId { get; set; }
    }

    public class DestinationAccountInformation
    {
        public string AccountNumber { get; set; }
        public long Amount { get; set; }
        public string DestinationComment { get; set; }

    }
}
