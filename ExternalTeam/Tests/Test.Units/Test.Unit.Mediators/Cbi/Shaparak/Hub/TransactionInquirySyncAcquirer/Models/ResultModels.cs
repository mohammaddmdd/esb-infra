using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models
{
    public class ResultTest
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }
        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        public static ResultTest Set(Message message, ResponseTest model, List<ErrorItemWithValue> errors = null)
        {
            if (message == null)
                return null;

            return new ResultTest
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ErrorList = errors,
                ResultData = ResultDataTest.Set(model)
            };
        }
    }
}
