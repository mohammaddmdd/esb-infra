using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddAssuranceToIlcCreditService.Models
{
    public interface IRequestBody { }

    public class InputRequestModelTest : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CreditNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string AssuranceSerial { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string UsedCost { get; set; }
    }
}
