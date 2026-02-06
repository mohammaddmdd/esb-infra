using Newtonsoft.Json;

namespace Mediator.In.Core.ReturnChequeIssuance.Models.ExtraInfoModels
{
    public class ExtraInfo
    {
        [JsonProperty("EXTRA_INFO_KEY")]
        public string ExtraInfoKey { get; set; }

        [JsonProperty("EXTRA_INFO_VALUE")]
        public string ExtraInfoValue { get; set; }
    }
}
