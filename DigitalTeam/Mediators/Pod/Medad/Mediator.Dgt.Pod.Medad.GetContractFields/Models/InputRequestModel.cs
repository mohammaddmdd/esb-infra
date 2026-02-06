using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Medad.GetContractFields.Models
{
    public class InputRequest
    {
        /// <summary>
        ///مقدار شناسه دریافتی 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdentifierValue { get; set; }

        /// <summary>
        ///مشخص کننده شناسه دریافتی
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// پارامتر های تو در تو
        /// </summary>
        public bool? Nested { get; set; }

        /// <summary>
        /// پارامتر های سطح یک نمایش داده شود یا خیر؟
        /// </summary>
        public bool? InnerFields { get; set; }
    }
}
