using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels
{
    public class ResponseBranchDebt
    {
        [JsonProperty("bill_identifier")]
        public long? BillIdentifier { get; set; }

        [JsonProperty("emoji_code")]
        public string EmojiCode { get; set; } //TODO: type

        [JsonProperty("total_register_debt")]
        public long? TotalRegisterDebt { get; set; }

        [JsonProperty("payment_identifier")]
        public long? PaymentIdentifier { get; set; }

        [JsonProperty("total_bill_debt")]
        public long? TotalBillDebt { get; set; }

        [JsonProperty("other_account_debt")]
        public long? OtherAccountDebt { get; set; }

        [JsonProperty("payment_dead_line")]
        public DateTime? PaymentDeadLine { get; set; }

        [JsonProperty("last_read_date")]
        public DateTime? LastReadDate { get; set; }

        [JsonProperty("last_sale_year")]
        public long? LastSaleYear { get; set; }

        [JsonProperty("last_sale_prd")]
        public long? LastSalePrd { get; set; }
    }
}
