using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.CalculatePayaCommissionAndSendDateTime.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string CreationDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)")]
        public string CreationTime { get; set; }
        public string FileContent { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Amount { get; set; }
        public int? DestBankCode { get; set; }
        public bool? IsGroupCt { get; set; }
    }
}
