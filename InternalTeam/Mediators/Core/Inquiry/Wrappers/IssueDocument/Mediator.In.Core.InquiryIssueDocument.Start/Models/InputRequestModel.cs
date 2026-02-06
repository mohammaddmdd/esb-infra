using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiryIssueDocument.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        public int Size { get; set; }
        public int Offset { get; set; }
        public string PodTransactionId { get; set; }
        public List<string> PodTransactionIdList { get; set; }
        public string ServiceName { get; set; }
        public string AsyncTrackerId { get; set; }
        public string MetaData { get; set; }
    }
}
