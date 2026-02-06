using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.SamaCheque.AddCheque.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(AddChequeResult addChequeResult, Message message, List<ErrorItem> errorList = null)
        {
            if (addChequeResult == null || message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorList,
                ResultData =  ResultData.Set(addChequeResult) 
            };
        }
    }

    public class ResultData
    {
        public string RequestDateTime { get; set; }
        public string RequestInfo { get; set; }
        public long? ReturnValue { get; set; }

        public static ResultData Set(AddChequeResult addChequeResult)
        {
            if (addChequeResult == null)
                return null;
            return new ResultData
            {
                RequestDateTime = new PersianDateTimeHelper(addChequeResult.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = addChequeResult.RequestInfo,
                ReturnValue = addChequeResult.ReturnValue
            };
        }

    }
}
