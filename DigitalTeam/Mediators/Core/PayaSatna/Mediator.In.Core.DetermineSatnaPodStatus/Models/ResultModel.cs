using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.In.Core.DetermineSatnaPodStatus.Models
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
        public string TransactionNumber { get; set; }

        public string TotalCost { get; set; }

        public string TransactionCode { get; set; }

        public DateTime TransactionDate { get; set; }

        public static Result Set(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new Result
            {
                TransactionCode = responseModel.TransactionCode,
                TransactionNumber = responseModel.TransactionNumber,
                TotalCost = responseModel.TotalCost,
                TransactionDate= DateTime.Now
            };
        }
    }
}

