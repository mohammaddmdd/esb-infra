using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountBalance.Models.SubModels
{
    public class OutputResponse
    {
        [JsonProperty("actualBalance")]
        public ulong? Actualbalance { get; set; }

        [JsonProperty("holdBalance")]
        public ulong? HoldBalance { get; set; }

        [JsonProperty("quarterBalance")]
        public ulong? QuarterBalance { get; set; }

        [JsonProperty("totalAmount")]
        public ulong? TotalAmount { get; set; }

        [JsonProperty("accountType")]
        public int? AccountType { get; set; }

        [JsonProperty("accountTitle")]
        public string AccountTitle { get; set; }

        [JsonProperty("accountNo")]
        public string AccountNo { get; set; }

        [JsonProperty("availableBalance")]
        public long? AvailableBalance { get; set; }
    }
}
