using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.External.Insurance.BatchInquiryPersonByNidBirthDate.Request.Models
{
    public class RequestModel
    {

        [JsonProperty(Required = Required.Always)]
        public Driver Driver { get; set; }

        public Contarct Contarct { get; set; }
    }
    public class Driver
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string BirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string NationalCode { get; set; }
    }

    public class Contarct
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS:FFF)")]
        public string BirthDate { get; set; }
    }
}



