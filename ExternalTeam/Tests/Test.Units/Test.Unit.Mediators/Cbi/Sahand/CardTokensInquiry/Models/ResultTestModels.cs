using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest CreateSuccess(Message message, SuccessResponseTest response)
        {
            return new ResultTest
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultDataTest.CreateSuccessResult(response.Result),
                ErrorList = null
            };
        }

        public static ResultTest CreateUnsuccess(Message message, string trace, List<ErrorItem> errorList)
        {
            return new ResultTest
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = UnsuccessResultDataTest.CreateUnsuccessResult(trace),
                ErrorList = errorList
            };
        }
    }
}
