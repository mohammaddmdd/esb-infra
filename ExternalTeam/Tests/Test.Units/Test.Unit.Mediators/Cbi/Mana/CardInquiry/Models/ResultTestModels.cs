using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItemWithValue> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTest ResultData { get; set; }

        internal static ResultTest Set(Message message, SuccessResponseTest successResponse = null, List<ErrorItemWithValue> errorItems = null)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultDataTest.Set(successResponse),
                ErrorList = errorItems == null || !errorItems.Any() ? null : errorItems
            };
        }
    }
}
