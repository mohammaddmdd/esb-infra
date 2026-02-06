using Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam4.Models
{

    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }
    public class SuccessResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultDataModel ResultData { get; set; }
        

        public static IResult Set(Message message, Response response)
        {
            if (message == null) return null;

            return new SuccessResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultDataModel.Set(response?.Result.Data.GetEstelam4Response.Return)
            };
        }


        public static IResult SetWithException(Message message, Response response, object exception)
        {
            if (message == null)  return null;

            var res = new SuccessResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = ResultDataModel.Set(response?.Result.Data.GetEstelam4Response.Return,exception)
            };
            return res;
        }
    }

    public class FailedResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public static IResult Set(Message message)
        {
            if (message is null) return null;

            return new FailedResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1
            };
        }
    }

}
