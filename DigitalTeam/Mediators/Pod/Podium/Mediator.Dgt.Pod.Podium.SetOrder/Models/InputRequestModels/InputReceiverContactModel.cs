using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels
{
    public class InputReceiverContact
    {
        /// <summary>
        ///کد پستی گیرنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PostalCode { get; set; }

        /// <summary>
        ///کد شهر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string City { get; set; }

        /// <summary>
        ///ادرس گیرنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Address { get; set; }

        /// <summary>
        ///شماره تلفن  گیرنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PhoneNumber { get; set; }

        /// <summary>
        ///کد ملی گیرنده
        /// </summary>
        public string NationalCode { get; set; }
    }
}
