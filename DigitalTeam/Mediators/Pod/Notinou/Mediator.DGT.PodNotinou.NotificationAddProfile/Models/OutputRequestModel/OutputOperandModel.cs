using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel
{
    public class OutputOperand
    {
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        internal static OutputOperand Create(InputOperand data)
        {
            if (data == null)
                return null;

            return new OutputOperand()
            {
                Action = data.Action.ToSafeString(),
                Type = data.Type.ToSafeString(),
                Name = data.Name.ToSafeString(),
            };
        }
    }
}
