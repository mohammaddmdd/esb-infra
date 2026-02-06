using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Pod.SmsService.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("errorDescription")]
        public object ErrorDescription { get; set; }

        [JsonProperty("errorCode")]
        public long ErrorCode { get; set; }

        [JsonProperty("content")]
        public ContentResponse Content { get; set; }

        [JsonProperty("totalCount")]
        public long TotalCount { get; set; }

        [JsonProperty("lastUpdated")]
        public object LastUpdated { get; set; }

        [JsonProperty("price")]
        public double Price { get; set; }
    }
    public  class ContentResponse
    {
        [JsonProperty("messageId")]
        public Guid MessageId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
