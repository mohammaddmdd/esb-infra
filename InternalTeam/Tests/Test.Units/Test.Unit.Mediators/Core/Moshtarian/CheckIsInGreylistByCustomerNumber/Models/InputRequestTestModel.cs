using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Moshtarian.CheckIsInGreylistByCustomerNumber.Models
{
    public class InputRequestTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string CustomerNumber { get; set; }
    }
}
