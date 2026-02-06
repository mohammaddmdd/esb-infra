using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResponseModels
{
    public class ResponseCustomerAccount
    {
        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("depositAccountNumber")]
        public string DepositAccountNumber { get; set; }

        [JsonProperty("depositAccountNumberName")]
        public string DepositAccountNumberName { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("withdrawableAmount")]
        public decimal? WithdrawableAmount { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("blocked")]
        public bool? Blocked { get; set; }

        [JsonProperty("cartable")]
        public bool? Cartable { get; set; }
    }
}
