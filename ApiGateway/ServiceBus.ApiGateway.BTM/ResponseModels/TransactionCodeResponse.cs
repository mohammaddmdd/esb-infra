
namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    public class TransactionCodeResponseModel
    {
        public bool IsSuccess { get; set; }
        public string TrxCode { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
}
