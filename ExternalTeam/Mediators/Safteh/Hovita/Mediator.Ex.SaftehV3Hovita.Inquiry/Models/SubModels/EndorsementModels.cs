using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.Inquiry.Models.SubModels
{
    public class EndorsementResponse
    {
        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("ownerType")]
        public string OwnerType { get; set; }

        [JsonProperty("ownerFullName")]
        public string OwnerFullName { get; set; }

        [JsonProperty("ownerCellPhone")]
        public string OwnerCellPhone{ get; set; }
     
        [JsonProperty("ownerAddress")]
        public string OwnerAddress { get; set; }
       
        [JsonProperty("ownerAccountNumber")]
        public string OwnerAccountNumber { get; set; }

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

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }        
    }

    public class EndorsementResult
    {
        public string OwnerNN { get; set; }

        public string OwnerType { get; set; }

        public string OwnerFullName { get; set; }

        public string OwnerCellPhone { get; set; }

        public string OwnerAddress { get; set; }

        public string OwnerAccountNumber { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string PaymentPlace { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        internal static EndorsementResult Create(EndorsementResponse endorsements)
        {
            if (endorsements is null) return null;

            return new EndorsementResult
            {
                OwnerNN = endorsements.OwnerNN,
                OwnerAccountNumber = endorsements.OwnerAccountNumber,
                OwnerCellPhone = endorsements.OwnerCellPhone,
                OwnerFullName = endorsements.OwnerFullName,
                OwnerAddress = endorsements.OwnerAddress,
                CreationDate = endorsements.CreationDate,
                PaymentPlace = endorsements.PaymentPlace,
                CreationTime = endorsements.CreationTime,
                Description = endorsements.Description,
                OwnerType = endorsements.OwnerType,
                RecipientCellphone = endorsements.RecipientCellphone,
                RecipientFullName = endorsements.RecipientFullName,
                RecipientNN = endorsements.RecipientNN,
                RecipientType = endorsements.RecipientType
            };
        }
    }
}
