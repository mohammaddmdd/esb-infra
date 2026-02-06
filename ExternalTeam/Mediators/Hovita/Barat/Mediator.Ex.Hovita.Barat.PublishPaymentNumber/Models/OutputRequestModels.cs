using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.PublishPaymentNumber.Models
{
    public class OutputRequest
    {
        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [JsonProperty("issuerNN")]
        public string IssuerNationalNumber { get; set; }

        [JsonProperty("issuerSanaCheck")]
        public bool IssuerSanaCheck { get; set; }

        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        [JsonProperty("recipientNN")]
        public string RecipientNationalNumber { get; set; }

        [JsonProperty("ownerType")]
        public string OwnerType { get; set; }

        [JsonProperty("ownerNN")]
        public string OwnerNationalNumber { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("sepamCode")]
        public string SepamCode { get; set; }    

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                SepamCode = inputRequest.SepamCode,
                OwnerType = inputRequest.OwnerType,
                IssuerType = inputRequest.IssuerType,
                RecipientType = inputRequest.RecipientType,
                IssuerSanaCheck = inputRequest.IssuerSanaCheck,
                OwnerNationalNumber = inputRequest.OwnerNationalNumber,
                IssuerNationalNumber = inputRequest.IssuerNationalNumber,
                RecipientNationalNumber = inputRequest.RecipientNationalNumber                
            };
        }
    }
}
