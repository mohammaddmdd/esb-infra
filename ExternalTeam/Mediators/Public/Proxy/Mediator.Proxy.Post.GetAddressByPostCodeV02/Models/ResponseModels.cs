namespace Mediator.Proxy.Post.GetAddressByPostCodeV02.Models
{
    public class Response
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ResultData> ResultData { get; set; }
    }
}
