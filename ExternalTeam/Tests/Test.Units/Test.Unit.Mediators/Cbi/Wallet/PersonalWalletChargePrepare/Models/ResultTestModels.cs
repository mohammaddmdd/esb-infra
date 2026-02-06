using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;


namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultDataTest ResultData { get; set; }

        internal static ResultTest Create(Message message, ResponseTest response)
        {
            if (message == null) return null;

            return new ResultTest
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = SubModels.ResultDataTest.Create(response)
            };
        }
    }
}
