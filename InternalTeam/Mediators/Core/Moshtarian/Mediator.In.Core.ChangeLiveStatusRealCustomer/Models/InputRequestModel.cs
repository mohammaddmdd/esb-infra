using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.ChangeLiveStatusRealCustomer.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool ChangeStatus { get; set; }
        public string Description { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string DeathDate { get; set; }
    }
}
