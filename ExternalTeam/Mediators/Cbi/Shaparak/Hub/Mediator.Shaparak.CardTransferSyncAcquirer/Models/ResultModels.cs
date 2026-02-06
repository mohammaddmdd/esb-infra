using ResultData = Mediator.Shaparak.CardTransferSyncAcquirer.Models.SubModels.ResultData;
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Shaparak.CardTransferSyncAcquirer.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }
        public static Result Create(Message message, Response response, List<ErrorItemWithValue> errors = null)
        {
            if (message is null) return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response),
                ErrorList = errors
            };
        }

    }
}
