using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.SelfCallBlockAmount.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }

        public string TransactionDate { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}