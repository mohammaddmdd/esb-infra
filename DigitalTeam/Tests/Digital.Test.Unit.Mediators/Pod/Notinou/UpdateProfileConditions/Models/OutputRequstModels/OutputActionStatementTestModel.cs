using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.OutputRequstModels
{
    public class OutputActionStatementTest
    {
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        public static OutputActionStatementTest Create(InputActionStatementTest data)
        {
            if (data == null)
                return null;

            return new OutputActionStatementTest
            {
                Action = data.Action,
                Name = data.Name,
                Type = data.Type
            };
        }
    }
}