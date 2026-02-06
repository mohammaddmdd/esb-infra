using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sahand.Provisioning.Models.SubModels;

namespace Mediator.Ex.Sahand.Provisioning.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }
    }

    public class SuccessResult : Result
    {
        public SuccessResultData ResultData { get; set; }

        public static SuccessResult Create(Message message, SuccessResponse response)
        {
            if (message is null || response is null)
                return null;

            return new SuccessResult()
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Create(response)
            };
        }
    }

    public class UnsuccessResult : Result
    {
        public UnsuccessResultData ResultData { get; set; }

        public static UnsuccessResult Create(Message message, long trace, List<ErrorItemWithValue> errorItems, Response response = null)
        {
            if (message is null)
                return null;

            return new UnsuccessResult()
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = UnsuccessResultData.Create(trace, response),
                ErrorList = errorItems is null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
