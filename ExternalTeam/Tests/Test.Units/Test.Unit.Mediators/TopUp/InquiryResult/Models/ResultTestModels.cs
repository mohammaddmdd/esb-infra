using Test.Unit.Mediators.TopUp.InquiryResult.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Mediators.TopUp.InquiryResult.Shares;

namespace Test.Unit.Mediators.TopUp.InquiryResult.Models
{
    public class BaseResultTest
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }
    public class ResultTest : BaseResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        internal static ResultTest Create(Message message, InputRequestTest inputRequest, QueueResultDataTest data)
        {
            if (message is null || inputRequest is null || data is null) return null;
            return new ResultTest
            {
                IsSuccess = message.RsCode == (int)RsCodeTypeTest.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Create(inputRequest, data)
            };
        }
    }
}
