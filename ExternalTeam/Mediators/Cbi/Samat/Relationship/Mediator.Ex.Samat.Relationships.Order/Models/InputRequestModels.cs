using Mediator.Ex.Samat.Relationships.Order.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Samat.Relationships.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string SamatRequestNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CustomerType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114")]
        public string NationalIdOrLegalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(8:8)=>1114")]
        public string BirthDateOrRegisterDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Relation> Relations { get; set; }
    }
}
