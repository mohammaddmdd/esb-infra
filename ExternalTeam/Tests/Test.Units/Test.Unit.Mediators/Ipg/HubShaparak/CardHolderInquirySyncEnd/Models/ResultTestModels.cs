using System;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Models.SubModels;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest CreateSuccess(Message message, ResponseTest response, DateTime registrationDateTime)
        {
            if (message == null || response == null)
                return null;

            return new ResultTest
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Set(response, registrationDateTime)
            };
        }

        public static ResultTest CreateFailed(Message message)
        {
            if (message == null)
                return null;

            return new ResultTest
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage
            };
        }
    }
}
