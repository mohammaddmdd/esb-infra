using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Models
{
    public class InputRequestModelTest
    {
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string NationalCode { get; set; }

        public int FirstIndex { get; set; }

        public int RequestCount { get; set; } = 7;

        public bool? Ascension { get; set; }
    }
}
