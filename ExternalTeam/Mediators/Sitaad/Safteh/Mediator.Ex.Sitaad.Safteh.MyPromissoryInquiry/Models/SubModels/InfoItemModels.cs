using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models.SubModels
{
    public class InfoItem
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

        [JsonProperty("issuerAccountNumbe")]
        public string IssuerAccountNumbe { get; set; }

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

    public class InfoItemResult
    {
        public string Role { get; set; }
        public string PromissoryId { get; set; }
        public string IssuerType { get; set; }
        public string IssuerNN { get; set; }
        public string IssuerCellphone { get; set; }
        public string IssuerFullName { get; set; }
        public string IssuerAccountNumbe { get; set; }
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
        
        public static InfoItemResult Create(InfoItem infoItem)
        {
            if (infoItem == null)
                return null;

            return new InfoItemResult
            {
                Role = infoItem.Role,
                PromissoryId = infoItem.PromissoryId,
                IssuerType = infoItem.IssuerType,
                IssuerNN = infoItem.IssuerNN,
                IssuerCellphone = infoItem.IssuerCellphone,
                IssuerFullName = infoItem.IssuerFullName,
                IssuerAccountNumbe = infoItem.IssuerAccountNumbe,
                IssuerAddress = infoItem.IssuerAddress,
                RecipientType = infoItem.RecipientType,
                RecipientNN = infoItem.RecipientNN,
                RecipientCellphone = infoItem.RecipientCellphone,
                RecipientFullName = infoItem.RecipientFullName,
                PaymentPlace = infoItem.PaymentPlace,
                Amount = infoItem.Amount,
                RemainingAmount = infoItem.RemainingAmount,
                DueDate = infoItem.DueDate,
                Description = infoItem.Description,
                PaymentId = infoItem.PaymentId,
                CreationDate = infoItem.CreationDate,
                CreationTime = infoItem.CreationTime,
                State = infoItem.State,
                Transferable = infoItem.Transferable,
                AgentName = infoItem.AgentName,
                EnAgentName = infoItem.EnAgentName,
                IsEndorsed = infoItem.IsEndorsed,
                IsGuaranteed = infoItem.IsGuaranteed
            };
        }
    }
}
