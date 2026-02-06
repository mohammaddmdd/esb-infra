using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.ResponseModels
{
    public class ResponseDepositBroker
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("recordVersion")]
        public long? RecordVersion { get; set; }

        [JsonProperty("createDate")]
        public string CreateDate { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("blockTime")]
        public string BlockTime { get; set; }

        [JsonProperty("blockedAmount")]
        public decimal? BlockedAmount { get; set; }

        [JsonProperty("planUniqueNumber")]
        public long? PlanUniqueNumber { get; set; }

        [JsonProperty("planName")]
        public string PlanName { get; set; }

        [JsonProperty("planDescription")]
        public string PlanDescription { get; set; }

        [JsonProperty("planRecordStatus")]
        public long? PlanRecordStatus { get; set; }

        [JsonProperty("planCancelType")]
        public long? PlanCancelType { get; set; }

        [JsonProperty("brokerPermission")]
        public long? BrokerPermission { get; set; }

        [JsonProperty("brokerTransferAmount")]
        public decimal? BrokerTransferAmount { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }
    }
}
