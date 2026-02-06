using Newtonsoft.Json;

namespace Mediator.Ex.Bpi.Insurance.GetPremiumInfo.Models.SubModels
{
    public class Validation
    {
        [JsonProperty("errMsgKey")]
        public string ErrMsgKey { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
