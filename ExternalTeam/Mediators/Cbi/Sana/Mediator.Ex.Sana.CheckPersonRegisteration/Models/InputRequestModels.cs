using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sana.CheckPersonRegisteration.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نوع شخص استعلام شونده :ایرانی حقیقی1 - ایرانی حقوقی2
        /// </summary>
        [JsonProperty(Required = Required.Always)]        
        public int PersonType { get; set; }

        /// <summary>
        /// کد ملی شخص استعالم شونده یا شناسه حقوقی اشخاص حقوقی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalityCode { get; set; }
    }
}
