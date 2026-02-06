using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels
{
    public class ServiceStatus
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
    }
}
