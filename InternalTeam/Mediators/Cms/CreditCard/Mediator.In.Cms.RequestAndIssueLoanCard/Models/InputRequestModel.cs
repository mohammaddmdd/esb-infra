using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.RequestAndIssueLoanCard.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FacilityAccountNumber { get; internal set; }

        [JsonProperty(Required = Required.Always)]
        public int CardGroupCode { get; internal set; }

        public string AdditionalField { get; internal set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerNumber { get; internal set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string BranchCode { get; internal set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
    }
}