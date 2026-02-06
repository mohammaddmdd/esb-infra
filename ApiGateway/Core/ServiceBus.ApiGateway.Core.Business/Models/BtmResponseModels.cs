using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class BtmResponseModel<T>
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public T ResultData { get; set; }
    }
    public class BtsResponseIncludeHttpResponseModel<T>: BtmResponseModel<T>
    {
        public ResponseMessage HttResponse { get; set; }
    }
}
