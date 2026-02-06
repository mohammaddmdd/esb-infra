using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Cheque.Withraw
{
    public interface IResultModel
    {
         int RsCode { get; set; }
         string UID { get; set; }
         string Message { get; set; }
         bool IsSuccess { get; set; }
         ResultData ResultData { get; set; }
    }

    public class ResultModel : IResultModel
    {
        public int RsCode { get; set; }
        public string UID { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }

        public static ResultModel Set(int rsCode, string uid, GeneralVO model)
        {
            return new ResultModel
            {
                IsSuccess=rsCode==1,
                RsCode = rsCode,
                Message=model.errorMessage,
                UID =uid,
                ResultData = new ResultData { TransactionCode = model.transactionCode }
            };
        }
    }
    public class ResultData
    {
        public string TransactionCode { get; set; }
    }
}
