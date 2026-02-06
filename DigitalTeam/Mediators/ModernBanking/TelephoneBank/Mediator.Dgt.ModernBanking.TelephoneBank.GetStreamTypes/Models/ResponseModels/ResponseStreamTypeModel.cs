using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamTypes.Models.ResponseModels
{
    public class ResponseStreamType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public long? Value { get; set; }
    }
}