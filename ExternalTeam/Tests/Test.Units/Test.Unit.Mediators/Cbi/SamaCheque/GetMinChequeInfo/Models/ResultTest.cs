
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Shares;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models
{
    public interface IResultTest { }
    public class ResultTest : IResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

    }
    public class SuccessResultTest : ResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SuccessResultDataTest ResultData { get; set; }
        internal static SuccessResultTest Create(Message message, GetMinimumChequeInfoByIdChequeResultTest response)
        {
            if (message is null || response is null)
                return null;
            return new SuccessResultTest
            {
                IsSuccess = message.RsCode == (int)RsCodeTypeTest.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = SuccessResultDataTest.Create(response)
            };
        }
    }

    public class UnsuccessResultTest : ResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public UnsuccessResultDataTest ResultData { get; set; }
        internal static UnsuccessResultTest Create(Message message, GetMinimumChequeInfoByIdChequeResultTest response, List<ErrorItem> errors)
        {
            if (message is null || response is null)
                return null;
            return new UnsuccessResultTest
            {
                ErrorList = errors,
                IsSuccess = message.RsCode == (int)RsCodeTypeTest.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = UnsuccessResultDataTest.Create(response)
            };
        }
    }
}
