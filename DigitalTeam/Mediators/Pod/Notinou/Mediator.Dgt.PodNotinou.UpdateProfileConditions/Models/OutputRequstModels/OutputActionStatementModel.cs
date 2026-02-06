using Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models.OutputRequstModels
{
    internal class OutputActionStatement
    {
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        public static OutputActionStatement Create(InputActionStatement data)
        {
            if (data == null)
                return null;

            return new OutputActionStatement
            {
                Action = data.Action,
                Name = data.Name,
                Type = data.Type
            };
        }
    }
}