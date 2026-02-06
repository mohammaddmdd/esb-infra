using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Shared;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ChequeUnBlockResultDataTest ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static ResultTest Set(Message message, string requestTraceId, List<ErrorItem> errors = null)
        {

            if (message == null)
                return null;
            return new ResultTest
            {
                IsSuccess = message.RsCode == (int)ChequeUnBlockTestRsCodes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = ChequeUnBlockResultDataTest.Set(requestTraceId)
            };
        }
    }
}
