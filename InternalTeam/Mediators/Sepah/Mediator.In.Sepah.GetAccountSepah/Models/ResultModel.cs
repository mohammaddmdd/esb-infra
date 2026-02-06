using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Sepah.GetAccountSepah.Models
{
    public class ResultModel
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        public static string Set(int errorCode, string errorMessage)
        {
            return new ResultModel
            {
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            }.ToJson();
        }
    }
}
