using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResponseModels
{
    internal class ResponseMatchedDeposit
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }

        [JsonProperty("match")]
        public bool? Match { get; set; }
    }
}