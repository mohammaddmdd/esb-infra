using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models.ResponseModels
{
    public class ResponseMatchedDeposit
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }

        [JsonProperty("match")]
        public bool? Match { get; set; }
    }
}