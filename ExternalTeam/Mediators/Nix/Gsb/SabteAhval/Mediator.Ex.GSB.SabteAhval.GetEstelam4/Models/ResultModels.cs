using Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models.SubModels;
using Mediator.Ex.GSB.SabteAhval.GetEstelam4.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models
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

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static IResult Create(Message message, Response response, string traceId = null)
        {
            if (message == null)
                return null;

            return new SuccessResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultDataModel.Set(response?.Result?.Data?.GetEstelam4Response?.Return, traceId: traceId)
            };
        }

        public static IResult SetWithException(Message message, Response response, object exception = null, string traceId = null)
        {
            if (message == null)
                return null;

            var res = new SuccessResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = ResultDataModel.Set(response?.Result?.Data?.GetEstelam4Response?.Return, exception, traceId)
            };
            return res;
        }
    }

    public class FailedResultModel : IResult
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public UnsuccessResultData ResultData { get; set; }

        public static IResult Create(Message message, string traceId = null)
        {
            if (message is null)
                return null;

            return new FailedResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = UnsuccessResultData.Set(traceId)
            };
        }
    }
}
