using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        internal static ResultTest CreateSuccess(Message message, SuccessResponseTest response)
        {
            if (message == null || response == null)
                return null;
            return new ResultTest
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Create(response.Result)
            };
        }

        internal static ResultTest CreateUnsuccess(Message message, List<ErrorItemWithValue> errors)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage,
                ErrorList = errors != null && errors.Any() ? errors : null
            };
        }
    }
}
