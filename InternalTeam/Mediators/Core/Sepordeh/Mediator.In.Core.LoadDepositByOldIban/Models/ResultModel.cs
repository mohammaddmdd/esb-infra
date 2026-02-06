using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.LoadDepositByOldIban.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }
    }
    public class Result
    {
        public string DepositNumber { get; set; }
        public string NewIban { get; set; }
        public string Title { get; set; }

        public static Result Set(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new Result
            {
                DepositNumber = responseModel.DepositNumber,
                NewIban = responseModel.NewIban,
                Title = responseModel.Title
            };
        }
    }
}
