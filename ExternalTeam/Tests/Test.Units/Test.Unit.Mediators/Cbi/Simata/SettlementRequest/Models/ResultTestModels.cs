using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }
        public static ResultTest Create(Message message, ResponseTest response)
        {
            if (message == null || response == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == 1 ? ResultDataTest.Create(response) : null
            };
        }
    }
}
