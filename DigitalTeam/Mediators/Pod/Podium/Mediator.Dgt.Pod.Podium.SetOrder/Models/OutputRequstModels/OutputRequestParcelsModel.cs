using Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels;
using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.OutputRequstModels
{
    public class OutputRequestParcels
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("weight")]
        public float Weight { get; set; }

        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("dimension")]
        public OutputRequestDimension Dimension { get; set; }

        internal static OutputRequestParcels Create(InputParcels data)
        {
            if (data == null)
                return null;

            return new OutputRequestParcels
            {
                Id = data.Id,
                Weight = data.Weight,
                Value = data.Value,
                Content = data.Content,
                Dimension = OutputRequestDimension.Create(data.Dimension)
            };
        }
    }
}
