using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public SubModels.ResultDataTest ResultData { get; set; }

        internal static ResultTest CreateSuccess(Message message, ResponseTest response, string requestTraceId)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = SubModels.ResultDataTest.Set(response, requestTraceId),
            };
        }

        internal static ResultTest CreateUnsuccess(Message message, string requestTraceId)
        {
            if (message == null) return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = SubModels.ResultDataTest.Set(requestTraceId)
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
                ResultData = SubModels.ResultDataTest.Set(requestTraceId)
            };
        }
    }
}
