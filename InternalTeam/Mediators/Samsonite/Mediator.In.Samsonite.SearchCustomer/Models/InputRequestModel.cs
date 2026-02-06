using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Samsonite.SearchCustomer.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        //[JsonProperty("nationalCode")]
        //public string NationalCode { get; set; }

        //[JsonProperty("customerNumber")]
        [JsonProperty("customerNumber",Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerNumber { get; set; }

        [JsonProperty("customerType")]
        public string CustomerType { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }
}

