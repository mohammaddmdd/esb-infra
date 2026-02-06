using EsbResultData = Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Models.SubModels.ResultData;
using Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public static Result Create(Message message, Response response)
        {
            if (message == null || response == null) return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == (int)RsCodeType.SuccessResult ? EsbResultData.Create(response) : null
            };
        }
    }
}