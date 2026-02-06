using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubTestModels.ResultDataTest ResultData { get; set; }

        internal static ResultTest CreateSuccess(Message message, ResponseTest response, string requestTraceId)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SubTestModels.SuccessResultDataTest.Create(response, requestTraceId),
            };
        }        

        internal static ResultTest CreateUnsuccess(Message message, string requestTraceId, List<ErrorItem> errors)
        {
            if (message == null) return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ErrorList = errors != null && errors.Any() ? errors : null,
                ResultData = SubTestModels.ResultDataTest.Create(requestTraceId)
            };
        }
    }
}
