using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Safteh.IssuesFinalizedPdf.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData= Mediator.Ex.Safteh.IssuesFinalizedPdf.Models.SubModels.ResultData;

namespace Mediator.Ex.Safteh.IssuesFinalizedPdf.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message, Response response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
