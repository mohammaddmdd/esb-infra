using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.IPG.ChargeCard.Aggregator.Models.SubModels;

namespace Mediator.IPG.ChargeCard.Aggregator.Models
{
    public class Result 
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultChargeCard ResultData { get; set; }                
    }

    public class ResultChargeCard : Result
    {
        public new ResultDataChargeCard ResultData { get; set; }

        public static ResultChargeCard Set(string message, int rsCode, List<ErrorItem> errors, ResultDataChargeCardResponse response)
        {
            if (message == null)
                return null;

            return new ResultChargeCard()
            {
                IsSuccess = rsCode == 1,
                RsCode = rsCode,
                Message = message,
                ErrorList = errors,
                ResultData = ResultDataChargeCard.Set(response)
            };
        }
    }    
}
