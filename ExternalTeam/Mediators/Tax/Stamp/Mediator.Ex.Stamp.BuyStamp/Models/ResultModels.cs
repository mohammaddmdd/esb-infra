using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Stamp.BuyStamp.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultData = Mediator.Ex.Stamp.BuyStamp.Models.SubModels.ResultData;


namespace Mediator.Ex.Stamp.BuyStamp.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, string trackingCode, Response response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response, trackingCode)
            };
        }
    }
}
