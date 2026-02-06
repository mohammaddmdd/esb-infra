using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Charging.ReserveTransaction.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
        public string Sender { get; set; }

        public string Guid { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CompanyCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChargeCount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long ChargeAmt { get; set; }
        public string ClientGuid { get; set; }
    }
}
