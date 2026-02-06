using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Ex.Chakad.ChallengeCode.Models.SubModels
{
    public class CustomerInput
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class CustomerOutput
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static CustomerOutput Set(CustomerInput customer)
        {
            if(customer == null) return null;

            return new CustomerOutput
            {
                ShahabId = customer.ShahabId,
                IdCode = customer.IdCode,
                IdType = customer.IdType
            };
        }
    }
}
