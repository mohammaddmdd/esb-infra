using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.GetOwnerAndSignerDeposit.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataModel> ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, OwnerAndSignerDepositReturnVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = ResultDataModel.Set(responseModel)
            }.ToJson();
        }
    }

    
}

