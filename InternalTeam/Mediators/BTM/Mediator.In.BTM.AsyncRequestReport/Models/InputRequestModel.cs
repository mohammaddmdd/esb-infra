namespace Mediator.In.BTM.AsyncRequestReport.Models
{
    public class InputRequestModel
    {
        public string FromTransactionDate { get; set; }
        public string ToTransactionDate { get; set; }
        public string AsyncTrackerId { get; set; }
        public List<string> PodTransactionIdList { get; set; }
        public string MetaData { get; set; }
    }
}
