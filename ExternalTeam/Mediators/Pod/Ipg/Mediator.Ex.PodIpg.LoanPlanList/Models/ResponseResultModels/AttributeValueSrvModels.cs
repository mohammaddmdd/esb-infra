using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels
{
    public class AttributeValueSrv
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }   
}
