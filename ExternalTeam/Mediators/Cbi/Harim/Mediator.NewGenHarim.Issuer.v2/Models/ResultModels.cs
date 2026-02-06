using Mediator.NewGenHarim.Issuer.v2.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.NewGenHarim.Issuer.v2.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public ResultDataModel ResultData { get; set; }

        public static Result Create(Message message, string mobile, string dataValidUntilTimestamp, string pan)
        {
            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Set(mobile, dataValidUntilTimestamp, pan)
            };
        }

        public static Result Create(Message message)
        {
            return new Result()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode
            };
        }
    }
}
