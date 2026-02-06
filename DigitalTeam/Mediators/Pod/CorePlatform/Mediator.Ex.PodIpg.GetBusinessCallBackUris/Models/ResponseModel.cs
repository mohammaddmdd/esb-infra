using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("messageId")]
        public long? MessageId { get; set; }

        [JsonProperty("message")]
        public string Message{ get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("count")]
        public int? Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("result")]
        public List<ResponseCallBackUri> Result { get; set; }
    }
}
