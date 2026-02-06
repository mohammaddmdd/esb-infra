using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.DeadCustomerDepositInfo.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string Date { get; set; }
    }
}
