using Mediator.Dgt.Pod.CorePlatform.CheckCommercialPodDeposit.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CheckCommercialPodDeposit.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره شبا پادی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Iban { get; set; }

        public void SetOutputIban(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(Iban))
                Iban = Iban.RemoveIBansIR(logger);
        }
    }
}
