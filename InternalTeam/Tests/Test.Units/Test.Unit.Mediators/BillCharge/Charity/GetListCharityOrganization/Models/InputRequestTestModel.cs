using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Models
{
    public class InputRequestTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ClientGuid { get; set; }
        public string TerminalType { get; set; }
        public string Sender { get; set; }
        public string ProductId { get; set; }
    }
}
