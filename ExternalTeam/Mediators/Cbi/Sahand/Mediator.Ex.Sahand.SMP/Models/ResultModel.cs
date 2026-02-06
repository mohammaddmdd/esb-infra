using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Sahand.SMP.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }        
        public ResultDataModel ResultData { get; set; }

        internal static Result SetSuccess(Message message, string response)
        {           
            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultDataModel.Set(response)
            };
        }

        internal static Result SetFailed(Message message)
        {
            if (message == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage                                
            };
        }
    }
}
