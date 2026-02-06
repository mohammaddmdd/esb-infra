using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendFax.Models
{
    internal class InputRequest
    {
        /// <summary>
        ///شماره تماس
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationPhoneNumber { get; set; }

        /// <summary>
        ///محتوای فکس (آدرس فایل یا متن کدگذاری شده)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FaxContent { get; set; }
    }
}