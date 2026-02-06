using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.MyPromissoryInquiry.Models.SubModels
{
    public class PromissoryListResponse
    {
        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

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
        public string RecipientNN { get; set; }

        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }

        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("remainingAmount")]
        public long? RemainingAmount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("paymentId")]
        public long? PaymentId { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("transferable")]
        public bool? Transferable { get; set; }

        [JsonProperty("agentName")]
        public string AgentName { get; set; }

        [JsonProperty("enAgentName")]
        public string EnAgentName { get; set; }

        [JsonProperty("isEndorsed")]
        public bool? IsEndorsed { get; set; }

        [JsonProperty("isGuaranteed")]
        public bool? IsGuaranteed { get; set; }        
    }

    public class PromissoryListResult
    {
        public string Role { get; set; }

        public string PromissoryId { get; set; }

        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public string IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string PaymentPlace { get; set; }

        public long? Amount { get; set; }

        public long? RemainingAmount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public long? PaymentId { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public string State { get; set; }

        public bool? Transferable { get; set; }

        public string AgentName { get; set; }

        public string EnAgentName { get; set; }

        public bool? IsEndorsed { get; set; }

        public bool? IsGuaranteed { get; set; }

        public static PromissoryListResult Set(PromissoryListResponse response)
        {
            if (response is null)
                return null;

            return new PromissoryListResult
            {
                AgentName = response.AgentName,
                Amount = response.Amount,
                CreationDate = response.CreationDate,
                CreationTime = response.CreationTime,
                Description = response.Description,
                PaymentId = response.PaymentId,
                DueDate = response.DueDate,
                EnAgentName = response.EnAgentName,
                IsEndorsed = response.IsEndorsed,
                IsGuaranteed = response.IsGuaranteed,
                IssuerAccountNumber = response.IssuerAccountNumber,
                IssuerAddress = response.IssuerAddress,
                IssuerCellphone = response.IssuerCellphone,
                IssuerFullName = response.IssuerFullName,
                IssuerNN = response.IssuerNN,
                IssuerType = response.IssuerType,
                PaymentPlace = response.PaymentPlace,
                PromissoryId = response.PromissoryId,
                RecipientCellphone = response.RecipientCellphone,
                RecipientFullName = response.RecipientFullName,
                RecipientNN = response.RecipientNN,
                RecipientType = response.RecipientType,
                RemainingAmount = response.RemainingAmount,
                Role = response.Role,
                State = response.State,
                Transferable = response.Transferable
            };
        }
    }
}
