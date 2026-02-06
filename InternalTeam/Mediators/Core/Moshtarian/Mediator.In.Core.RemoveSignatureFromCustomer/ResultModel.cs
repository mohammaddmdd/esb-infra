using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.RemoveSignatureFromCustomer
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, SignatureVO responseModel = null)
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
        public string Message { get; set; }
        public static Result Set(SignatureVO responseModels)
        {
            if (responseModels == null)
                return null;

            return new Result
            {
                Message = responseModels.Message
            };
        }
    }
}

