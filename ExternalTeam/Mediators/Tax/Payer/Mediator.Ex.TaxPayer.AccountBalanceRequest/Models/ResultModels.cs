using Newtonsoft.Json;
using System.Collections.Generic;
using Newtonsoft.Json.Serialization;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Models
{
    public class Result
    {
        [JsonProperty("messageId")]
        public int MessageId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class SuccessResult : Result
    {
        [JsonProperty("dtl")]
        public string Dtl { get; set; }

        public static SuccessResult CreateSuccessResult(Message message, string ecryptDtl)
        {
            if (message == null)
                return null;

            return new SuccessResult
            {
                MessageId = message.RsCode,
                Message = message.EnMessage,
                Dtl = ecryptDtl
            };
        }
    }

    public class FailedResult : Result
    {
        [JsonProperty("dtl")]
        public List<string> Dtl { get; set; }

        public static FailedResult CreateUnsuccessResult(Message message)
        {
            if (message == null)
                return null;

            return new FailedResult
            {
                MessageId = message.RsCode,
                Message = message.FaMessage,
                Dtl = new List<string>()
            };
        }
    }
}
