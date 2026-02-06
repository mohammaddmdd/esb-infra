using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.SamaCheque.EditCheque.Models
{
    public interface IResultModel
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }
    public class ResultModel : IResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }
        internal static IResultModel CreateSuccessResponse(Message message, EditChequeResult response)
        {
            if (message == null || response == null)
                return null;
            return new ResultModel()
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(response)
            };
        }
        internal static IResultModel CreateFailedResponse(Message message, List<ErrorItem> errorResponseList, EditChequeResult response)
        {
            if (message == null || response == null)
                return null;
            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = FailedResultData.Set(response),
                ErrorList = errorResponseList
            };
        }
    }
    public class ResultData
    {
        public string RequestInfo { get; set; }
        public string RequestDateTime { get; set; }
    }
    public class FailedResultData : ResultData
    {
        public static ResultData Set(EditChequeResult response)
        {
            if (response == null)
                return null;

            return new FailedResultData
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo,
            };
        }
    }
    public class SuccessResultData : ResultData
    {
        public bool ReturnValue { get; set; }

        public static ResultData Set(EditChequeResult response)
        {
            if (response == null)
                return null;

            return new SuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo,
                ReturnValue = response.ReturnValue
            };
        }
    }
}
