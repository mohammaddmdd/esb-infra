using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Mediator.In.Switch.GetMonitoringInformation.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("responseCode")]
        public string ResponseCode { get; set; }
        [JsonProperty("data")]
        public List<string> Data { get; set; }
    }
}
