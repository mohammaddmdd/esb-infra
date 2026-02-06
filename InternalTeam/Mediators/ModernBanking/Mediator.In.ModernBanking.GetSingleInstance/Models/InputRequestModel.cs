using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.GetSingleInstance.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int InstanceId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TransactionTypeCode { get; set; } = "1";
    }
}

