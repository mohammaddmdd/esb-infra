using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels
{
    public class OutputRequestActionStatement
    {
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        internal static OutputRequestActionStatement Set(InputActionStatement data)
        {
            if (data == null)
                return null;

            return new OutputRequestActionStatement
            {
                Action = data.Action,
                Name = data.Name,
                Type = data.Type
            };
        }
    }
}
