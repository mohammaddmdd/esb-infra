using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels
{
    public class InputRequestParcselDimensionModel
    {
        /// <summary>عرض بسته - سانتی متر</summary>
        [JsonProperty(Required = Required.Always)]
        public int Width { get; set; }

        /// <summary>طول بسته - سانتی متر</summary>
        [JsonProperty(Required = Required.Always)]
        public int Height { get; set; }

        /// <summary>ارتفاع بسته - سانتی متر</summary>
        [JsonProperty(Required = Required.Always)]
        public int Depth { get; set; }
    }
}
