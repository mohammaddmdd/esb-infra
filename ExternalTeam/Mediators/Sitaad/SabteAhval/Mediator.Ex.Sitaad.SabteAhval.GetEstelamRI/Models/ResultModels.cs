using Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Models
{
    public interface IResponseBody { }
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }
    public class SuccessResultModel : IResult, IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static IResult Set(Message message, Response response)
        {
            if (message == null) return null;

            return new SuccessResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultData.Create(response.Result.Data.GetEstelamRiResponse?.Return)
            };
        }
    }

    public class FailedResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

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
