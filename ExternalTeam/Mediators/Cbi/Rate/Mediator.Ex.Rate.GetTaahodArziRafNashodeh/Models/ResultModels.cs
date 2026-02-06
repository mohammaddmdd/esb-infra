using Newtonsoft.Json;
using ResultData =Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, ReturnResult response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
