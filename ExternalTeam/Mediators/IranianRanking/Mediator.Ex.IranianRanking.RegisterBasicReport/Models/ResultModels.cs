using ResultData = Mediator.Ex.IranianRanking.RegisterBasicReport.Models.SubModels.ResultData;
using Mediator.Ex.IranianRanking.RegisterBasicReport.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.RegisterBasicReport.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response = null, List<ErrorItem> errors = null)
        {
            if (message == null) return null;
            return new Result
            {
                ErrorList = errors,
                IsSuccess = (message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.InformationNotReceivedFromServerSide),
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Create(response)
            };
        }

    }
}
