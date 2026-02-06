using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ResultData = Mediator.Shaparak.TransactionInquirySyncAcquirer.Models.SubModels.ResultData;

namespace Mediator.Shaparak.TransactionInquirySyncAcquirer.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Set(Message message, Response model, List<ErrorItemWithValue> errors = null)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ErrorList = errors,
                ResultData = ResultData.Set(model)
            };
        }
    }
}
