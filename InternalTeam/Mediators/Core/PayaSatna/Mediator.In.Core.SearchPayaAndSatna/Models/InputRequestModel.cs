using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchPayaAndSatna.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string EndToEndId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string DueDate { get; set; }

        public string TransactionId { get; set; }
    }
}
