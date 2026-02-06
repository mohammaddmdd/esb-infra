using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResultModelBuilder
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Create(Message message, bool isSuccess, Response response)
        {
            return new ResultTest()
            {
                IsSuccess = isSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Create(response)
            };
        }
    }
}