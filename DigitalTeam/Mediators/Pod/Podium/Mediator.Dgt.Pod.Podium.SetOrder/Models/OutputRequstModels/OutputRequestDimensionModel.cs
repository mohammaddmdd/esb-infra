using Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels;
using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.OutputRequstModels
{
    public class OutputRequestDimension
    {
        [JsonProperty("width")]
        public string Width { get; set; }

        [JsonProperty("height")]
        public string Height { get; set; }

        [JsonProperty("depth")]
        public string Depth { get; set; }

        internal static OutputRequestDimension Create(InputDimension data)
        {
            if (data == null)
                return null;

            return new OutputRequestDimension
            {
                Depth = data.Depth,
                Height = data.Height,
                Width = data.Width
            };
        }
    }
}
