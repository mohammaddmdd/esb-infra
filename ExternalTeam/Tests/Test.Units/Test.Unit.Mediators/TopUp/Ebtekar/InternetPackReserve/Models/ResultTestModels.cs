using Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Create(Message message, ResponseTest response)
        {
            if (message == null || response == null) return null;
            return new ResultTest
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == 1 ? ResultDataTest.Create(response) : null
            };
        }
    }
}
