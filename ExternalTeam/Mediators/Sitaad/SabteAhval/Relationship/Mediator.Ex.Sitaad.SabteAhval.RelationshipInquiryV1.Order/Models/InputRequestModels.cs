using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public long PersonNin { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(7:7)=>1114")]
        public string DateOfBirthSun { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Relation> Relations { get; set; }
    }
}
