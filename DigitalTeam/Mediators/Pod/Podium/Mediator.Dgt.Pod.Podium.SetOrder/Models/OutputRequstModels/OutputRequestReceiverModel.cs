using Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels;
using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.OutputRequstModels
{
    public class OutputRequestReceiver
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("contact")]
        public OutputRequestReceiverContact Contact { get; set; }

        internal static OutputRequestReceiver Create(InputReceiver data)
        {
            if (data == null)
                return null;

            return new OutputRequestReceiver
            {
                Name = data.Name,
                Contact = OutputRequestReceiverContact.Create(data.Contact)
            };
        }
    }
}
