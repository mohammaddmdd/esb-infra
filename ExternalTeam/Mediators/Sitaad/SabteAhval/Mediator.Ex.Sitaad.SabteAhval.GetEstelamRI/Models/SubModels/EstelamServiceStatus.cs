using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class EstelamServiceStatus
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
    }
}
