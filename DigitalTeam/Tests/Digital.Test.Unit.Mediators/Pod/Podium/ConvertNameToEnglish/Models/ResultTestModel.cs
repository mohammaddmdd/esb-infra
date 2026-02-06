using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models
{
    internal class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Create(Message message, ResponseTest response, ResponseInnerResultTest responseInnerResult)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = message.RsCode == RsCodeResource.SuccessResult.ToSafeInt(),
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Create(response, responseInnerResult)
            };
        }
    }
}
