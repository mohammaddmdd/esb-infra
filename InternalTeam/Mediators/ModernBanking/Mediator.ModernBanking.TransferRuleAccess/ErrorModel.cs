using Newtonsoft.Json;

namespace Mediator.ModernBanking.TransferRuleAccess
{
    class ErrorModel
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}