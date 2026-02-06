using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels
{
    public class InputParcels
    {
        /// <summary>
        ///شماره بسته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        ///وزن بسته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public float Weight { get; set; }

        /// <summary>
        ///ارزش بسته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Value { get; set; }

        /// <summary>
        ///محتویات بسته ارسالی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Content { get; set; }

        /// <summary>
        ///مشخصات فیزیکی بسته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputDimension Dimension { get; set; }

    }
}
