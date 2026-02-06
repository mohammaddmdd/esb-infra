using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseTagTrees
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
