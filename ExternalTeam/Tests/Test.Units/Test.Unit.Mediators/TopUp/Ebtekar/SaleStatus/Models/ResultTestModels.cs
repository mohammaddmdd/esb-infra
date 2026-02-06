using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Create(Message message, ResponseTest response)
        {
            return new ResultTest
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataTest.Set(response)
            };
        }
    }
}
