using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Set(Message message, SuccessResponseTestModel response = null, List<ErrorItemWithValue> errorItems = null)
        {
            if (message == null) return null;

            return new ResultTest()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Set(response),
                ErrorList = errorItems == null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
