using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.Request.Models
{
    public class PayaInputRequestModel
    {
        public string TransactionId { get; set; }
        public string PodTransactionId { get; set; }
        public List<string> TransactionIdList { get; set; }
        public List<string> PodTransactionIdList { get; set; }
        public int Size { get; set; }
        public int Offset { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }
    }
}
