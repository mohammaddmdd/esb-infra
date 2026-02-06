using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.RequestModelBuilder
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int CardAccountGroupCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssueDate { get; set; }

        public string CardPAN { get; set; }
    }
}