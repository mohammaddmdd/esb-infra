using Mediator.Ex.Sahand.PaymentAppEnrollment.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sahand.PaymentAppEnrollment.Models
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
        public static SuccessResult Create(Message message, SahandSuccessResponse response)
        {
            if (message is null || response is null)
                return null;

            return new SuccessResult()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Create(response)
            };
        }
    }
    public class UnsuccessResult : Result
    {
        public FailedResultData ResultData { get; set; }
        internal static UnsuccessResult Create(Message message, long trace, List<ErrorItemWithValue> errorItems, Response response = null)
        {
            if (message == null)
                return null;

            return new UnsuccessResult()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = FailedResultData.Create(trace, response) ,
                ErrorList = errorItems is null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
