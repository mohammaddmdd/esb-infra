using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.CardInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره کارت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string CardNumber { get; set; }
    }
}
