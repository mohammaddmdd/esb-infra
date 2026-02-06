using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.BlockDepositNegativeAmount.Model
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, GeneralVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public string NegativeBlockOrUnBlockLetterId { get; set; }
        public string TransactionDate { get; set; }
        public static Result Set(GeneralVO responseModel)
        {
            if (responseModel == null)
                return null;
            return new Result
            {
                NegativeBlockOrUnBlockLetterId = responseModel.otherValues.GetValue("blockOrUnBlockLetterId"),
                TransactionDate = responseModel.requestDateTime
            };
        }
    }
}
