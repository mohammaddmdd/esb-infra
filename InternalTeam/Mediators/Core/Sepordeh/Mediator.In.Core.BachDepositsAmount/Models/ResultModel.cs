using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.BachDepositsAmount.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode,string depositNumber=null, ResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels, depositNumber)
            }.ToJson();
        }
    }
    public class Result
    {
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawAmount { get; set; }
        public string DepositNumber { get; set; }
     
        public static Result Set(ResponseModel responseModel,string depositNumber)
        {
            if (responseModel == null)
                return null;

            return new Result
            {
                CurrentAmount = responseModel.CurrentAmount,
                CurrentWithdrawAmount = responseModel.CurrentWithdrawAmount,
                DepositNumber = depositNumber
            };
        }
    }
}

