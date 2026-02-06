using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendCallOtp.Models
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
        ///کد ارسالی جهت پخش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OtpCode { get; set; }

        /// <summary>
        /// نوع پخش صدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int OtpType { get; set; }
    }
}