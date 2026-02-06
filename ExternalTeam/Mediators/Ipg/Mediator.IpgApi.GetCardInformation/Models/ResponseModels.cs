namespace Mediator.IpgApi.GetCardInformation.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string ResultData { get; set; }
        public string RefNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
        public string Amount { get; set; }
        public string TrackingNumber { get; set; }
        public List<string> ExtraData { get; set; }
    }
}
