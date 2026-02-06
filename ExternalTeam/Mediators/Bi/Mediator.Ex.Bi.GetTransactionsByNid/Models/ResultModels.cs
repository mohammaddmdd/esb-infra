using ResultData = Mediator.Ex.Bi.GetTransactionsByNid.Models.SubModels.ResultData;
using Mediator.Ex.Bi.GetTransactionsByNid.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Bi.GetTransactionsByNid.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItems> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, Response response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                Message = message.FaMessage,                
            };
        }
    }
}
