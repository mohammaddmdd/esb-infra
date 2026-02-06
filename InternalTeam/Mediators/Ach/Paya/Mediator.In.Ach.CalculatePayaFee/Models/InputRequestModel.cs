using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Ach.CalculatePayaFee.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]

        public int TotalTransactionCount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PodTransactionCount { get; set; }

        [JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public int NormalTransactionCount { get; set; }

        public long? DiscountPercent { get; set; }
    }
}