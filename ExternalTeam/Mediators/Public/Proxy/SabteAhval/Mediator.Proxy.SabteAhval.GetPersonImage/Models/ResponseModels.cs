namespace Mediator.Proxy.SabteAhval.GetPersonImage.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public ResponseResultData ResultData { get; set; }
    }

    public class ResponseResultData 
    {
        public string Image { get; set; }

        public object? Exceptions { get; set; }
    }
}