using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Switch.AtmReportChanges.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("responseCode")]
        public string ResponseCode { get; set; }

        [JsonProperty("data")]
        public string Data { get; set; }

        [JsonProperty("totalCount")]
        public string TotalCount { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }
    }
}
