using Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.OutputRequestModels
{
    public class OutputRequestParcselDimension
    {
        /// <summary>عرض بسته - سانتی متر</summary>
        [JsonProperty("width")]
        public int Width { get; set; }

        /// <summary>طول بسته - سانتی متر</summary>
        [JsonProperty("height")]
        public int Height { get; set; }

        /// <summary>ارتفاع بسته - سانتی متر</summary>
        [JsonProperty("depth")]
        public int Depth { get; set; }

        internal static OutputRequestParcselDimension Create(InputRequestParcselDimensionModel data)
        {

            if (data == null)
                return null;

            return new OutputRequestParcselDimension
            {
                Depth = data.Depth,
                Height = data.Height,
                Width = data.Width,
            };

        }

    }
}
