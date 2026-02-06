using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.Request.Models
{
    public class SatnaInputRequestModel
    {
       
       
        public string TypeId { get; set; }
        public string TransactionId { get; set; }
        public string PodTransactionId { get; set; }
        public List<string> TransactionIdList { get; set; }
        public List<string> PodTransactionIdList { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string RequestFromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string RequestToDate { get; set; }
        public int Size { get; set; }
        public int Offset { get; set; }
    }
}
