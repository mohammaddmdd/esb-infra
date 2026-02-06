using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.PersonalAccessible.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد پرسنل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PersonnelCode { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }
    }
}
