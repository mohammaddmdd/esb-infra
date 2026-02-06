using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeUnBlock.Shared;
using Mediator.Ex.Chakad.ChequeUnBlock.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.ChequeUnBlock.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ChequeUnBlockResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {

            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)ChequeUnBlockRsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = ChequeUnBlockResultData.Set(requestTraceId)
            };
        }
    }
}
