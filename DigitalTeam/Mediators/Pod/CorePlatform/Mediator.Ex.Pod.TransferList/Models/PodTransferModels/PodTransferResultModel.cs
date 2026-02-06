using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.TransferList.Models.PodTransferModels
{
    public class PodTransferResult
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public PodTransferResultData ResultData { get; set; }

        internal static PodTransferResult Create(Message message, Response response, bool isSuccess)
        {
            if (message == null)
                return null;
            return new PodTransferResult()
            {
                Message = message.FaMessage,
                IsSuccess = isSuccess,
                RsCode = message.RsCode,
                ResultData = PodTransferResultData.Create(response)
            };
        }
    }
}
