using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels
{
    public class InputReceiver
    {
        /// <summary>
        ///نام و نام خانوادگی گیرنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Name { get; set; }

        /// <summary>
        ///اطلاعات تماس گیرنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputReceiverContact Contact { get; set; }
    }
}
