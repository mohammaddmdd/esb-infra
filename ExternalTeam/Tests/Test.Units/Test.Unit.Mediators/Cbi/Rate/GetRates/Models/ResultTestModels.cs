using Test.Unit.Mediators.Cbi.Rate.GetRates.Models.SubModels;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Rate.GetRates.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public GetRatesResultDataTest ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static ResultTest Set(Message message, GetRatesResultDataTest resultData, List<ErrorItem> errors = null)
        {
            if (message == null) return null;
            var err = new ResultTest
            {
                IsSuccess = message.RsCode == (int)GetRatesTestRsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errors,
                ResultData = resultData
            };
            return err;
        }
    }
}
