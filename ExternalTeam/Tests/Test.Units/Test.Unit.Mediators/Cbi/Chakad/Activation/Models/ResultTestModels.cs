using Test.Unit.Mediators.Cbi.Chakad.Activation.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.Activation.Shared;

namespace Test.Unit.Mediators.Cbi.Chakad.Activation.Models
{
    internal class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static ResultTest Set(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new ResultTest
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = ResultDataTest.Create(requestTraceId)
            };
        }
    }
}
