using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.ModernBanking.StartInstance.Models
{
    public interface IRequestBody { }

    public class InputRequestTestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int DesignId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public Data Data { get; set; }
    }

    public class Data
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestinationDeposit { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }
        public string SourceComment { get; set; }
        public string DestinationComment { get; set; }
        public string PaymentId { get; set; }

    }
}
