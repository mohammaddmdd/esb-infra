using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models
{
    public class InputRequest
    {
        ///// <summary>
        ///// شماره سپرده یا شبا
        ///// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumberOrIBAN { get; set; }
    }
}
