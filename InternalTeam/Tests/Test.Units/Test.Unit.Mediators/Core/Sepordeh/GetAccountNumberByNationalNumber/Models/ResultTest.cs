using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
namespace Test.Unit.Mediators.Core.Sepordeh.GetAccountNumberByNationalNumber.Models
{
    internal class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DepositListTest ResultData { get; set; }

        public static ResultTest Create(Message message, CustomerDepositListVO response)
        {
            return new ResultTest()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = message.RsCode == 1 ? DepositListTest.Create(response) : null
            };
        }
    }
}
