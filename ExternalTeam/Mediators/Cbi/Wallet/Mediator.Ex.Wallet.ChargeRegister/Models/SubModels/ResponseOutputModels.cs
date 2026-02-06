using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.ChargeRegister.Models.SubModels
{
    public class ResponseOutput
    {
        [JsonProperty("tryCount")]
        public int? TryCount { get; set; }
    }
}
