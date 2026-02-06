using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Models.ResultModels
{
    public class ResultTest
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static ResultTest CreateSuccess(Message message, string requestTraceId)
        {

            if (message == null)
                return null;
            return new ResultTest
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataTest.Create(requestTraceId)
            };
        }
        public static ResultTest CreateUnsuccess(Message message, string requestTraceId)
        {
            if (message == null)
                return null;

            return new ResultTest
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataTest.Create(requestTraceId)
            };
        }
        public static ResultTest CreateUnsuccess(Message message, string requestTraceId, List<ErrorItem> errors)
        {
            if (message == null)
                return null;

            return new ResultTest
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = errors != null && errors.Any() ? errors : null,
                ResultData = ResultDataTest.Create(requestTraceId)
            };
        }
    }
}
