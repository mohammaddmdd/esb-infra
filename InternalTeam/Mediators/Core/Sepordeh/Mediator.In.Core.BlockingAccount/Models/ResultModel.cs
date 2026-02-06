using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.BlockingAccount.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel blockingAccount = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(blockingAccount)
            }.ToJson();
        }
    }
    public class Result
    {
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }
        public static Result Set(ResponseModel blockingAccount)
        {
            if (blockingAccount == null)
                return null;
            return new Result
            {
                TraceNumber = blockingAccount.TraceNumber,
                TransactionDate = blockingAccount.RequestDateTime
            };
        }
    }
}
