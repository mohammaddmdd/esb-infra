using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.InputRequestModels
{
    public class InputRequestParcel
    {
        /// <summary>وزن بسته - کیلوگرم</summary>
        [JsonProperty(Required = Required.Always)]
        public int Weight { get; set; }


        /// <summary>ارزش بسته - ریال</summary>
        [JsonProperty(Required = Required.Always)]
        public int Value { get; set; }


        /// <summary>مشخصات فیزیکی بسته</summary>
        [JsonProperty(Required = Required.Always)]
        public InputRequestParcselDimensionModel Dimension { get; set; }
    }
}
