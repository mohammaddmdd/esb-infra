using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.BlockDepositAmount
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }

        public string TransactionDate { get; set; }

        public static string Set(Message message, string transactionDate, string blockOrUnBlockLetterId = null)
        {
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                BlockOrUnBlockLetterId = blockOrUnBlockLetterId,
                TransactionDate = transactionDate,
                RsCode = message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }
    }
}
