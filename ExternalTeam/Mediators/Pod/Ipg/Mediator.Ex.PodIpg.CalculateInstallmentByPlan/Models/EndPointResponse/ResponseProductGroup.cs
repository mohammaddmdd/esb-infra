using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseProductGroup
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("sharedAttributeCodes")]
        public List<string> SharedAttributeCodes { get; set; }
    }
}
