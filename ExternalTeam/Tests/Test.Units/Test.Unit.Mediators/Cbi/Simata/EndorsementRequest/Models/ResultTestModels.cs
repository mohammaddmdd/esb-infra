using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubTestModels.ResultDataTest ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        internal static ResultTest Create(Message message, ResponseTest response)
        {
            return new ResultTest
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = SubTestModels.ResultDataTest.Create(response)
            };
        }
    }
}
