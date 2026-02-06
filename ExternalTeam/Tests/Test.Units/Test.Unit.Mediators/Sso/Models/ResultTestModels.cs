using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Sso.Shared;
using Test.Unit.Mediators.Sso.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Sso.Models
{
    public interface IResponseBody { }

    public class ResultTest : IResponseBody
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTestModel ResultData { get; set; }

        public static ResultTest Create(Message message, ResponseTest response)
        {
            return new ResultTest
            {
                IsSuccess = message.RsCode == (int)RsCodeTypeTest.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataTestModel.Set(response)
            };
        }
    }
}
