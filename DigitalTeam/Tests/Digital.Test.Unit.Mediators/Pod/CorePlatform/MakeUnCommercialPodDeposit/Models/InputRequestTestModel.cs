using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// شماره شبا پادی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Iban { get; set; }
    }
}