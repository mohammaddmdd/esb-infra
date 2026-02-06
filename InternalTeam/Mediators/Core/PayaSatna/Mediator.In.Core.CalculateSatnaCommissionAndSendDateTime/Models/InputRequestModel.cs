using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.CalculateSatnaCommissionAndSendDateTime.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string CreationDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)")]
        public string CreationTime { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Amount { get; set; }

        public int? DestBankCode { get; set; }

        public string TransactionId { get; set; }
    }
}
