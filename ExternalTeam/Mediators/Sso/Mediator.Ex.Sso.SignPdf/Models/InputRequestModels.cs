using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sso.SignPdf.Models
{
    public class InputRequest
    {
        /// <summary>
        /// داده رشته را قبول می کند و برابر با داده ای می باشد که نیاز است امضای بانک بر روی آن اعمال گرد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }
    }
}
