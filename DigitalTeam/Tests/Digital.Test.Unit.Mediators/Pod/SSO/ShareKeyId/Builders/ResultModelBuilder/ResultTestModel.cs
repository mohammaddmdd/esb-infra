using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.SSO.ShareKeyId.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResultModelBuilder
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Create(Message message, Response response, string podResultMessage)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = message.RsCode == RsCodeResource.SuccessResult.ToSafeInt(),
                RsCode = message.RsCode,
                Message = podResultMessage,
                ResultData = ResultDataTest.Create(response)
            };
        }
    }
}