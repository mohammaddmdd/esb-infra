using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.CreateAttorneyDepositCustomer.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string PlanUniqueNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BrokerPermission { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BrokerTransferAmount { get; set; }
    }
}