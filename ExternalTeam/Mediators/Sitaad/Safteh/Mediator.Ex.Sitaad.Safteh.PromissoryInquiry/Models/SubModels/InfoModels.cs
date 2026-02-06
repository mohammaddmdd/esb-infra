using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models.SubModels
{
    public class Info
    {

        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [JsonProperty("issuerNN")]
        public string IssuerNn { get; set; }

        [JsonProperty("issuerCellphone")]
        public string IssuerCellphone { get; set; }

        [JsonProperty("issuerFullName")]
        public string IssuerFullName { get; set; }

        [JsonProperty("issuerAccountNumber")]
        public string IssuerAccountNumber { get; set; }

        [JsonProperty("issuerAddress")]
        public string IssuerAddress { get; set; }

        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        [JsonProperty("recipientNN")]
        public string RecipientNn { get; set; }

        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }

        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("remainingAmount")]
        public long? RemainingAmount { get; set; }

        [JsonProperty("issuerPostalCode")]
        public string IssuerPostalCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }

        [JsonProperty("agentName")]
        public string AgentName { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("transferable")]
        public bool? Transferable { get; set; }

        [JsonProperty("guarantors")]
        public List<GuaranteeInfo> Guarantors { get; set; }

        [JsonProperty("endorsements")]
        public List<RecipientOwnerInfo> Endorsements { get; set; }

        [JsonProperty("isEndorsed")]
        public bool? IsEndorsed { get; set; }

        [JsonProperty("isGuaranteed")]
        public bool? IsGuaranteed { get; set; }

        [JsonProperty("enAgentName")]
        public string EnAgentName { get; set; }

        [JsonProperty("tpn")]
        public string Tpn { get; set; }

        [JsonProperty("settlements")]
        public List<SettlementResponse> Settlements { get; set; }
    }
}
