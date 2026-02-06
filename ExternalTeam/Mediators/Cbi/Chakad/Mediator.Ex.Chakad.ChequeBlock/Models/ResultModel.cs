using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeBlock.Shares;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.ChequeBlock.Models.SubModels;

namespace Mediator.Ex.Chakad.ChequeBlock.Models
{
    internal class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {

            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = ResultDataModel.Create(requestTraceId)
            };
        }
    }
}
