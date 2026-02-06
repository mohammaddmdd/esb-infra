using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCenterInfo.Models.SubModels
{
    public class Error
    {
        [JsonProperty("id")]
        public List<string> Id { get; set; }
    }
}
