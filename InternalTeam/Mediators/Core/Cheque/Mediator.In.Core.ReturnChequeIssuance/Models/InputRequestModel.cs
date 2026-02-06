using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.ReturnChequeIssuance.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه وارد شده در سرویس درخواست صدور چک بانکی و رمزدار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Identifier { get; set; }

    }
}
