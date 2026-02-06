namespace Mediator.IpgApi.TransferCardToCard.Models
{
    public class Response
    {
        public string TransDate { get; set; }
        public int RsCode { get; set; }
        public long? RefNumber { get; set; }
        public int? SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string TrackingNumber { get; set; }
        public string Amount { get; set; }
        public List<string> ExtraData { get; set; }
    }
}
