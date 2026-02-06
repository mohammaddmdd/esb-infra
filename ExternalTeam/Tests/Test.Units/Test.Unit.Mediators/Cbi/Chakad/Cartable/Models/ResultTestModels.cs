using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Chakad.Cartable.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultDataTest ResultData { get; set; }

        public static ResultTest CreateSuccess(Message message, ResponseTest response, string requestTraceId)
        {
            if (message is null || response is null)
                return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = SubModels.SuccessResultDataTest.Create(response, requestTraceId),
            };
        }

        public static ResultTest CreateUnsuccess(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {
            if (message == null) return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ErrorList = errors != null && errors.Any() ? errors : null,
                ResultData = SubModels.ResultDataTest.Create(requestTraceId)
            };
        }
    }
}
