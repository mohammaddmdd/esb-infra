using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.ModernBanking.GetSingleInstance.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, string transactionTypeCode = null, ResponseModelSuccess response = null, ResponseModelFailed responseModelFailed = null)
        {
            if (message == null)
                return null;

            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataModel.Create(response, transactionTypeCode),
                ErrorList = responseModelFailed == null ? null : ResultDataModel.GenerateErrorListItem(responseModelFailed)
            }.ToJson();
        }
    }
}