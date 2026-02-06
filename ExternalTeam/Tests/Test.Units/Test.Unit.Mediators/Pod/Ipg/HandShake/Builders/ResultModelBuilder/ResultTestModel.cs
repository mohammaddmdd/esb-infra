using Mediator.Ex.PodIpg.HandShake.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResultModelBuilder
{
    public class ResultTest
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Set(Message message, Response response)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                Message = message.FaMessage,
                IsSuccess = message.RsCode == RsCodeResource.SuccessResult.ToSafeInt(),
                RsCode = message.RsCode,
                ResultData = message.RsCode == RsCodeResource.SuccessResult.ToSafeInt() ? ResultDataTest.Set(response) : null
            };
        }
    }
}