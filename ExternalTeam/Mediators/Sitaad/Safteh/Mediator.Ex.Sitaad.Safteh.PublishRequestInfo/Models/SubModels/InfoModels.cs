using Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models.SubModels;
using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("requestDTO")]
        public RequestDtoResponse RequestDTO { get; set; }
    }
}
