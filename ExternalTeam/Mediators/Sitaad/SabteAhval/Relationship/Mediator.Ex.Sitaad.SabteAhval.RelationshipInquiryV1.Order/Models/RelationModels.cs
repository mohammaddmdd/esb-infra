using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Order.Models
{
    public class Relation
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        //بفرستم ولی توی این لیست نباشه
        public RelationType RelationType { get; set; }
    }
}
