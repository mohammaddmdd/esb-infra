using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels
{
    public class ResponseAccountOwner
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }
    }
}
