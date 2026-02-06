using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiryPaya.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        public string PodTransactionId { get; set; }
        public List<string> PodTransactionIdList { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }

        public int Size { get; set; }

        public int Offset { get; set; }

        public string FromTransactionDate { get; set; }

        public string ToTransactionDate { get; set; }

        public string AsyncTrackerId { get; set; }
        public string MetaData { get; set; }
    }
}
