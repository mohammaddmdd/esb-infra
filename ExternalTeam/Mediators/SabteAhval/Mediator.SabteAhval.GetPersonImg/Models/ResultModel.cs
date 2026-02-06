using Mediator.SabteAhval.GetPersonImg.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.SabteAhval.GetPersonImg.Models
{
    public class SuccessResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }

        public static IResult Set(Message message, @return model)
        {
            if (message == null || model==null)
                return null;

            return new SuccessResult
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Set(model.image)
            };
        }
    }

    public class FailedResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public static IResult Set(Message message)
        {
            if (message == null)
                return null;

            return new FailedResult
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }

}
