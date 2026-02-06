using Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.OutputRequestModels
{
    public class OutputRequestParcel
    {
        /// <summary>وزن بسته - کیلوگرم</summary>
        [JsonProperty("weight")]
        public int Weight { get; set; }

        /// <summary>ارزش بسته - ریال</summary>
        [JsonProperty("value")]
        public int Value { get; set; }

        /// <summary>مشخصات فیزیکی بسته</summary>
        [JsonProperty("dimension")]
        public OutputRequestParcselDimension Dimension { get; set; }

        internal static OutputRequestParcel Create(InputRequestParcel data)
        {

            if (data == null)
                return null;

            return new OutputRequestParcel
            {
                Dimension = OutputRequestParcselDimension.Create(data.Dimension),
                Value = data.Value,
                Weight = data.Weight
            };
        }

    }
}
