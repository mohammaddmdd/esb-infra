using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models.InputRequestModels
{
    public class InputCustomizationRequestTest
    {
        /// <summary>
        /// قیمت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Price { get; set; }

        /// <summary>
        /// متن پیام منتسب به اکشن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Template { get; set; }

        /// <summary>
        /// عنوان منتسب به اکشن
        /// </summary>
        public string Title { get; set; }
    }
}
