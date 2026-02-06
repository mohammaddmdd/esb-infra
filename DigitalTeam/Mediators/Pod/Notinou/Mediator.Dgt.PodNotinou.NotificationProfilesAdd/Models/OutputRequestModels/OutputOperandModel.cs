using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputOperand
    {
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>
        /// که باید یکی از انواع [EMAIL, FAX, PUSH, SMS]
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }
    }
}

