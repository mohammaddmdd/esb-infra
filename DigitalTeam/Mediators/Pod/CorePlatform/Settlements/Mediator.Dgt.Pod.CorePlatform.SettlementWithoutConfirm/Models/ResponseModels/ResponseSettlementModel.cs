using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Models.ResponseModels
{
    public class ResponseSettlement
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("requestDate")]
        public long? RequestDate { get; set; }

        [JsonProperty("businessSoftSrv")]
        public ResponseBusinessSoft BusinessSoftSrv { get; set; }

        [JsonProperty("guildSrv")]
        public ResponseGuild GuildSrv { get; set; }

        [JsonProperty("settleDate")]
        public long? SettleDate { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("toolCode")]
        public string ToolCode { get; set; }

        [JsonProperty("toolId")]
        public string ToolId { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("settlementLogSrvs")]
        public List<ResponseSettlementLog> SettlementLogSrvs { get; set; }

        [JsonProperty("detailType")]
        public ResponseDetailType DetailType { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("instant")]
        public bool? Instant { get; set; }

        [JsonProperty("sendToBankDate")]
        public long? SendToBankDate { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("caller")]
        public ResponseCaller Caller { get; set; }

        [JsonProperty("doneDate")]
        public long? DoneDate { get; set; }

        [JsonProperty("documentItemId")]
        public long? DocumentItemId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("sourceDescription")]
        public string SourceDescription { get; set; }
    }
}