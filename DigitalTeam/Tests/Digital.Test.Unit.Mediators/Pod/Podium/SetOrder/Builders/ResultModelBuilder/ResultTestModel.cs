using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.SetOrder.Models;
using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Podium.SetOrder.Builders.ResultModelBuilder
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public ResultTest CreateSuccessful(Message message, Response response, ResponseInnerResult responseInnerResult)
        {
            return new ResultTest
            {
                IsSuccess = message.RsCode == RsCodeResource.SuccessResult.ToSafeInt(),
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataTest.Create(response, responseInnerResult)
            };
        }
    }
}