using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public interface IResultModel
    {
        bool IsSuccess { get; set; }
        int RsCode { get; set; }
        string Message { get; set; }
    }

    public class Result : IResultModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
       
        internal static IResultModel SetSuccessfulResult(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = SuccessResultData.Set(response)
            };
        }

        internal static IResultModel SetFailedResult(Message message, Response response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.RsCode == 0 && !string.IsNullOrEmpty(response?.Message) ? response.Message : message.FaMessage,
                ResultData = FailedResultData.Set(response.Reference)
            };
        }
    }
}
