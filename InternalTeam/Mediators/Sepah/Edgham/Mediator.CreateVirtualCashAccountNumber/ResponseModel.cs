using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CreateVirtualCashAccountNumber
{
    public interface IResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class SuccessResponseModel : IResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }

        public static IResponseModel Set(Message message, string response)
        {
            if (message == null)
                return null;
            return new SuccessResponseModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Set(response)
            };
        }
    }

    public class ResultData
    {
        public string VirtualCashAccountNumber { get; set; }

        public static ResultData Set(string response)
        {
            return new ResultData
            {
                VirtualCashAccountNumber=response
            };
        }
    }
}
