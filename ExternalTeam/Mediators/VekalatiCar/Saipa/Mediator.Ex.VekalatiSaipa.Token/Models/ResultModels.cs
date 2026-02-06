using Mediator.Ex.VekalatiSaipa.Token.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.VekalatiSaipa.Token.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public ResultDataModel ResultData { get; set; }


        public static Result Set(Message message, string token)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultDataModel.Set(token)
            };
        }

        public static Result Set(Message message, Response response)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultDataModel.Set(response.Token)
            };
        }
    }
}
