using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// عنوان برچسب
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TagName { get; set; }

        /// <summary>
        /// کد رنگ برچسب
        /// </summary>
        public string Color { get; set; }
    }
}
