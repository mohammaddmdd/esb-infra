using Newtonsoft.Json;
using System;

namespace Mediator.Ex.PodIpg.AccessTokenByCode.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("messageId")]
        public long? MessageId { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("header")]
        public ResponseHeader Header { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
    }

    public class ResponseHeader
    {
        [JsonProperty("X-Reference-Number")]
        public string XReferenceNumber { get; set; }

        [JsonProperty("Cache-Control")]
        public string CacheControl { get; set; }

        [JsonProperty("Access-Control-Allow-Origin")]
        public string AccessControlAllowOrigin { get; set; }

        [JsonProperty("Access-Control-Allow-Credentials")]
        public string AccessControlAllowCredentials { get; set; }

        [JsonProperty("Access-Control-Allow-Methods")]
        public string AccessControlAllowMethods { get; set; }

        [JsonProperty("Pragma")]
        public string Pragma { get; set; }

        [JsonProperty("Expires")]
        public string Expires { get; set; }

        [JsonProperty("Date")]
        public string Date { get; set; }

        [JsonProperty("Access-Control-Allow-Headers")]
        public string AccessControlAllowHeaders { get; set; }

        [JsonProperty("Content-Type")]
        public string ContentType { get; set; }
    }
}
