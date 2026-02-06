using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pol.PolPaymentOrder.Models
{
    public interface IResponseBody { }
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SuccessResult : Result, IResponseBody
    {
        public ResultData ResultData { get; set; }

        public static SuccessResult Create(Message message, Response response)
        {
            if (message == null)
                return null;

            return new SuccessResult
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(response)
            };
        }
    }

    public class FailedResult : Result
    {
        public static FailedResult Create(Message message)
        {
            if (message == null)
                return null;

            return new FailedResult
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
            };
        }
    }

    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;
            return new ResultData
            {
                ReferenceNumber = response.ReferenceNumber
            };
        }
    }
}
