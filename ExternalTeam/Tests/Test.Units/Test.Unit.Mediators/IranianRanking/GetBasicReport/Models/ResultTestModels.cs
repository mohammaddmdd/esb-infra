using Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels;
using Test.Unit.Mediators.IranianRanking.GetBasicReport.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public static ResultTest Create(Message message, List<ErrorItem> errors = null)
        {
            if (message == null) return null;
            return new ResultTest
            {
                ErrorList = errors,
                IsSuccess = message.RsCode == (int)RsCodeTypeTest.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            };
        }
    }
    public class ResultRealPersonTest : ResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataRealPersonTest ResultData { get; set; }


        public static ResultRealPersonTest Create(Message message, ResponseTest response)
        {
            if (message == null) return null;
            return new ResultRealPersonTest
            {
                IsSuccess = message.RsCode == (int)RsCodeTypeTest.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataRealPersonTest.Create(response)
            };
        }
    }
    public class ResultLegalPersonTest : ResultTest
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataLegalPersonTest ResultData { get; set; }


        public static ResultLegalPersonTest Create(Message message, ResponseTest response = null, List<ErrorItem> errors = null)
        {
            if (message == null) return null;
            return new ResultLegalPersonTest
            {
                ErrorList = errors,
                IsSuccess = message.RsCode == (int)RsCodeTypeTest.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataLegalPersonTest.Create(response)
            };
        }
    }

}
