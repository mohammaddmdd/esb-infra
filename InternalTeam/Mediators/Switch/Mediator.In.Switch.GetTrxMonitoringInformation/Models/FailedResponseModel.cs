using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Switch.GetTrxMonitoringInformation.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("responseCode")]
        public string ResponseCode { get; set; }

        [JsonProperty("data")]
        public List<string> Data { get; set; }
    }
}
