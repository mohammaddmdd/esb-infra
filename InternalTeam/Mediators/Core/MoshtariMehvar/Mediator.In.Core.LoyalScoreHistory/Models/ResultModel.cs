using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.LoyalScoreHistory.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == 1 ? new ResultData { Result = ResultData.Set(responseModel) }:null
            }.ToJson();
        }
    }

    public class ResultData
    {
        public List<Response> Result { get; set; }

        public static List<Response> Set(ResponseModel responseModel)
        {
            return responseModel?.Result;
        }
    }
    
}
