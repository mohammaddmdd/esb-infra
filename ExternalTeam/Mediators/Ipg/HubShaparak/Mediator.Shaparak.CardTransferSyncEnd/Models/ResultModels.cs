using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using EsbResultData = Mediator.Shaparak.CardTransferSyncEnd.Models.SubModels.ResultData;
using Mediator.Shaparak.CardTransferSyncEnd.Shares;

namespace Mediator.Shaparak.CardTransferSyncEnd.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        public static Result Create(Message message, DateTime? regDateTime, InputRequest inputRequest = null)
        {
            if (message == null) return null;
            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                ResultData = message.RsCode == (int)RsCodeType.SuccessResult ? EsbResultData.Create(inputRequest, regDateTime.Value) :null
            };
        }
    }
}
