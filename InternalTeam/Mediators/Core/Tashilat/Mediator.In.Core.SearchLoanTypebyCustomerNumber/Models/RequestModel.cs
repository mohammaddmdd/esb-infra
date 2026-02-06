using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.In.Core.SearchLoanTypebyCustomerNumber.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CustomerNumber { get; set; }
    }
}
