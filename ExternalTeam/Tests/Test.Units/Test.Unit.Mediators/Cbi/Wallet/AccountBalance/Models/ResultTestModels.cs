using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Shared;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultDataTest ResultData { get; set; }

        public static ResultTest Create(Message message, MessageTest response)
        {
            if (message is null || response is null)
                return null;
            return new ResultTest
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Create(response),
            };
        }
    }
}
