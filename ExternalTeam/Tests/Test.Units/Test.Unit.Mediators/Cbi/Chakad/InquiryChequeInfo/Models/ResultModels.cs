using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models
{
    public class BaseResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class ResultSuccessTest : BaseResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataSuccessTest ResultData { get; set; }

        public static ResultSuccessTest Create(Message message, ResponseTest response, string traceId)
        {
            if (message == null) return null;

            return new ResultSuccessTest
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = ResultDataSuccessTest.Set(response, traceId)
            };
        }
    }

    public class ResultFailedTest : BaseResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BaseResultDataTest ResultData { get; set; }

        public static ResultFailedTest Create(Message message, string traceId, List<ErrorItem> errorList)
        {
            if (message == null) return null;

            return new ResultFailedTest
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = BaseResultDataTest.Set(traceId),
                ErrorList = errorList
            };
        }
    }
}
