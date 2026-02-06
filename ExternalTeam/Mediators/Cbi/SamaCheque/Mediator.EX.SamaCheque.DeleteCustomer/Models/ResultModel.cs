using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.SamaCheque.DeleteCustomer.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.SamaCheque.DeleteCustomer.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(DeleteCustomerResult deleteCustomerResult, Message message, List<ErrorItem> errorList)
        {
            if (deleteCustomerResult == null || message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)ResultCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorList,
                ResultData = message.RsCode == (int)ResultCodeType.SuccessResult
                ? SuccessResultData.CreateSuccessResultData(deleteCustomerResult)
                : UnSuccessResultData.CreateUnuccessResultData(deleteCustomerResult),
            };
        }

    }

    public class ResultData
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }

    public class SuccessResultData : ResultData
    {
        public bool ReturnValue { get; set; }

        internal static ResultData CreateSuccessResultData(DeleteCustomerResult deleteCustomerResult)
        {
            if (deleteCustomerResult == null)
                return null;
            return new SuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(deleteCustomerResult.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = deleteCustomerResult.RequestInfo,
                ReturnValue = deleteCustomerResult.ReturnValue
            };
        }
    }
   
    public class UnSuccessResultData : ResultData
    {
        internal static ResultData CreateUnuccessResultData(DeleteCustomerResult deleteCustomerResult)
        {
            if (deleteCustomerResult == null)
                return null;
            return new UnSuccessResultData
            {
                RequestDateTime = new PersianDateTimeHelper(deleteCustomerResult.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = deleteCustomerResult.RequestInfo
            };
        }
    }
}
