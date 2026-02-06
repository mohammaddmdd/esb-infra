namespace Mediator.In.Core.InquirySatna.End.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        public string PodTransactionId { get; set; }
        public List<string> PodTransactionIdList { get; set; }
        public string RequestFromDate { get; set; }
        public string RequestToDate { get; set; }

        public string TypeId { get; set; }

        public int Size { get; set; }

        public int Offset { get; set; }
        public string FromTransactionDate { get; set; }

        public string ToTransactionDate { get; set; }

        public string AsyncTrackerId { get; set; }
        public string MetaData { get; set; }
    }
}
