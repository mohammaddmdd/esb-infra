using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.SetEndPointAddress.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TransactionTypeCode { get; set; } = "1";
    }
}

