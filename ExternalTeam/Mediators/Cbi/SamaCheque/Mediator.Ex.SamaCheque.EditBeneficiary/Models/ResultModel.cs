using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.SamaCheque.EditBeneficiary.Models
{
    public interface IResultModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
        List<ErrorItem> ErrorList { get; set; }
        ResultData ResultData { get; set; }
    }

    public class Result : IResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        public static IResultModel CreateSuccess(Message message, EditBeneficiaryResult response)
        {
            if (message == null || response == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(response)
            };
        }

        public static IResultModel CreateFailed(Message message, List<ErrorItem> errorList, EditBeneficiaryResult response)
        {
            if (message == null || response == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ErrorList = errorList,
                ResultData = FailedResultData.Set(response)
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
        public static ResultData Set(EditBeneficiaryResult response)
        {
            if (response == null)
                return null;

            return new FailedResultData
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo
            };
        }
    }

    public class SuccessResultData : ResultData
    {
        public bool ReturnValue { get; set; }

        public static ResultData Set(EditBeneficiaryResult response)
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
