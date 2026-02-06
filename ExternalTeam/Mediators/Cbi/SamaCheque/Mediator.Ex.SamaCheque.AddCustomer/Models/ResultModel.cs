using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.SamaCheque.AddCustomer.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataBase ResultData { get; set; }

        internal static ResultModel SetSuccess(Message message, AddCustomerResult addCustomerResult)
        {
            if (message == null || addCustomerResult == null)
                return null;

            return new ResultModel()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(addCustomerResult)
            };
        }

        internal static ResultModel SetFailed(Message message, AddCustomerResult addCustomerResult, List<ErrorItem> errors = null)
        {
            if (message == null || addCustomerResult == null)
                return null;

            return new ResultModel()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ResultData = FailedResultData.Set(addCustomerResult),
                ErrorList = errors
            };
        }
    }

    #region ResultData

    public class ResultDataBase
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
    }

    public class SuccessResultData : ResultDataBase
    {
        public bool ReturnValue { get; set; }

        internal static SuccessResultData Set(AddCustomerResult addCustomerResult)
        {
            if (addCustomerResult == null)
                return null;

            return new SuccessResultData()
            {
                RequestDateTime = new PersianDateTimeHelper(addCustomerResult.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = addCustomerResult.RequestInfo,
                ReturnValue = addCustomerResult.ReturnValue
            };
        }
    }

    public class FailedResultData : ResultDataBase
    {
        internal static FailedResultData Set(AddCustomerResult addCustomerResult)
        {
            if (addCustomerResult == null)
                return null;

            return new FailedResultData()
            {
                RequestDateTime = new PersianDateTimeHelper(addCustomerResult.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = addCustomerResult.RequestInfo,
            };
        }
    }

    #endregion
}
