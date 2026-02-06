using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels
{
    public class OutputRequestOperand
    {
        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
