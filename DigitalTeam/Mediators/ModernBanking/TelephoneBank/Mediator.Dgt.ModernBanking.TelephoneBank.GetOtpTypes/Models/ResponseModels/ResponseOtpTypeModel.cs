using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpTypes.Models.ResponseModels
{
    public class ResponseOtpType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public long? Value { get; set; }
    }
}