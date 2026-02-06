using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Core.UnblockDepositWithoutAmountPhoenix.Start.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
        
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(ResponseModel response)
        {
            return new ResultModel
            {
                IsSuccess = response.RsCode == 1,
                ResultData = response.RsCode == 1 ? new ResultDataModel(response.ResultData?.Result?.CreationDate) : null,
                RsCode = response.RsCode,
                Message = response.Message
            }.ToJson();
        }
    }
}
