using Mediator.Ex.Samat.Relationships.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Samat.Relationships.Order.Models.SubModels
{
    public class Relation
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public RelationType RelationType { get; set; }
    }
}
