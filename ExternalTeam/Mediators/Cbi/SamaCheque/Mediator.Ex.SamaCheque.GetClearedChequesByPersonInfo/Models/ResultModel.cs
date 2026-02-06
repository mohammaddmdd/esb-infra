using System;
using System.Text;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(GetClearedChequesByPersonInfoResult response, Message message, List<ErrorItem> errorList = null)
        {
            if (response == null || message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorList,
                ResultData = message.RsCode == 1 ? SuccessResultData.Set(response) : FailedResultData.Set(response)
            };
        }
    }
}
