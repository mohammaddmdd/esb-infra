
namespace Mediator.IpgApi.GeneralReverse.Models
{
    public class Response
    {
        public int RsCode { get; set; }
        public object ResultData { get; set; }
        public long? RefNumber { get; set; }
        public string TransDate { get; set; }
        public string Message { get; set; }
        public int? SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Amount { get; set; }
    }
}
