using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("ownerNN")]
        public string OwnerNationalNumber { get; set; }

        [JsonProperty("ownerSanaCheck")]
        public bool OwnerSanaCheck { get; set; }

        [JsonProperty("ownerCellphone")]
        public string OwnerCellPhone { get; set; }

        [JsonProperty("ownerAccountNumber")]
        public string OwnerAccountNumber { get; set; }

        [JsonProperty("ownerAddress")]
        public string OwnerAddress { get; set; }

        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        [JsonProperty("recipientNN")]
        public string RecipientNationalNumber { get; set; }

        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }

        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }        

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }       

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Description = inputRequest.Description,
                OwnerAddress = inputRequest.OwnerAddress,
                PaymentPlace = inputRequest.PaymentPlace,
                RecipientType = inputRequest.RecipientType,
                OwnerSanaCheck = inputRequest.OwnerSanaCheck,
                OwnerCellPhone = inputRequest.OwnerCellPhone,
                RecipientFullName = inputRequest.RecipientFullName,
                RecipientCellphone = inputRequest.RecipientCellphone,
                OwnerAccountNumber = inputRequest.OwnerAccountNumber,
                OwnerNationalNumber = inputRequest.OwnerNN,
                RecipientNationalNumber = inputRequest.RecipientNN,
                PromissoryId = inputRequest.PromissoryId,                
            };
        }
    }
}
