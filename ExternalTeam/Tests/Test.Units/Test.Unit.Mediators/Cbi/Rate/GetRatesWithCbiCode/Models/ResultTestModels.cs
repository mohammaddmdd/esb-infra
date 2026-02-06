using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models.SubModels;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Shared;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public GetRatesWithCbiCodeResultDataTest ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static ResultTest Set(Message message, GetRatesWithCbiCodeResultDataTest resultData, List<ErrorItem> errors = null)
        {
            if (message == null) return null;

            return new ResultTest
            {
                IsSuccess = message.RsCode == (int)GetRatesWithCbiCodeTestRsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = resultData
            };
        }
    }
}
