using System.Collections.Generic;
using System.Linq;
using Mediator.In.Pod.GetPublicKey.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.Extensions.Logging;
using Mediator.In.Pod.GetPublicKey.Helpers;
using Mediator.In.Pod.GetPublicKey.Models.ResponseModels;
using ResultDataModel = Mediator.In.Pod.GetPublicKey.Models.ResultData;

namespace Mediator.In.Pod.GetPublicKey.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RequestId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataModel> ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, ILogger logger, Response response = null)
        {

            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                RequestId = response?.RequestId,
                ResultData = ResultDataModel.Create(response, logger)
            }.ToJson();
        }
    }
}
