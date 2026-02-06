using System;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.ExceptionHandler.V20.Models
{
    public class EsbResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("response")]
        public long? Response { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        public static EsbResult Create(Message message, long rsCode, string providerCode)
        {
            return new EsbResult
            {
                Result = message.EnMessage,
                RequestId = $"{providerCode}{DateTime.Now:yyyyMMddHHmmssffffff}",
                Response = rsCode,
                Comment = message.FaMessage,
                Id = null
            };
        }
    }
}
