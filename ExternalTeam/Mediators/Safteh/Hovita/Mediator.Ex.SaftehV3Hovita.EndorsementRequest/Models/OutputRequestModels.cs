using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.EndorsementRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("ownerSanaCheck")]
        public bool OwnerSanaCheck { get; set; }

        [JsonProperty("ownerCellphone")]
        public string OwnerCellphone { get; set; }

        [JsonProperty("ownerAccountNumber")]
        public string OwnerAccountNumber { get; set; }

        [JsonProperty("ownerAddress")]
        public string OwnerAddress { get; set; }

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

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                OwnerAccountNumber= inputRequest.OwnerAccountNumber,
                RecipientCellphone=inputRequest.RecipientCellphone,
                RecipientFullName=inputRequest.RecipientFullName,
                OwnerCellphone=inputRequest.OwnerCellphone,
                OwnerSanaCheck=inputRequest.OwnerSanaCheck,
                RecipientType= inputRequest.RecipientType,
                OwnerAddress=inputRequest.OwnerAddress,
                PaymentPlace=inputRequest.PaymentPlace,
                PromissoryId=inputRequest.PromissoryId,
                RecipientNN= inputRequest.RecipientNN,
                Description=inputRequest.Description,
                OwnerNN= inputRequest.OwnerNN                
            };
        }
    }
}
