using ResultData = Mediator.Ex.Nix.Transport.TokenV3.Models.SubModels.ResultData;
using Mediator.Ex.Nix.Transport.TokenV3.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Nix.Transport.TokenV3.Shared;

namespace Mediator.Ex.Nix.Transport.TokenV3.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response = null)
        { 
            if(message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response.Result.Data)
            };
        }

        public static Result Create(Message message, RedisData response)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
