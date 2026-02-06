using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BillCharge.Inquiry.Models
{
   
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public int ProductId = 1;

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string PaymentId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string BillId { get; set; }

        public string ClientGuid { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Rial { get; set; }

        public bool PaymentDetails { get; set; }
    }
}
