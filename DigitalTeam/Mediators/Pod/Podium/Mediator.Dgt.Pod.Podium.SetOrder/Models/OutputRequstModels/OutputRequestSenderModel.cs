using Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels;
using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.OutputRequstModels
{
    public class OutputRequestSender
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("contact")]
        public OutputRequestSenderContact Contact { get; set; }

        internal static OutputRequestSender Create(InputSender data)
        {
            if (data == null)
                return null;

            return new OutputRequestSender
            {
                Name = data.Name,
                Contact = OutputRequestSenderContact.Create(data.Contact)
            };
        }
    }

}
