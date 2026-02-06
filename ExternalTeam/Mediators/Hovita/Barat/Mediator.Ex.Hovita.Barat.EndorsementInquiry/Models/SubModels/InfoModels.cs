using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.EndorsementInquiry.Models.SubModels
{
    public class Info
    {
        [JsonProperty("ownerNN")]
        public string OwnerNN { get; set; }

        [JsonProperty("ownerType")]
        public string OwnerType { get; set; }

        [JsonProperty("ownerCellphone")]
        public string OwnerCellphone { get; set; }

        [JsonProperty("ownerAddress")]
        public string OwnerAddress { get; set; }

        [JsonProperty("ownerAccountNumber")]
        public string OwnerAccountNumber { get; set; }

        [JsonProperty("ownerFullName")]
        public string OwnerFullName { get; set; }

        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        [JsonProperty("recipientNN")]
        public string RecipientNN { get; set; }

        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }

        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        [JsonProperty("recipientShahabId")]
        public string RecipientShahabId { get; set; }

        [JsonProperty("recipientBirthDate")]
        public string RecipientBirthDate { get; set; }

        [JsonProperty("recipientRegistrationDate")]
        public string RecipientRegistrationDate { get; set; }

        [JsonProperty("recipientBirthCityCode")]
        public string RecipientBirthCityCode { get; set; }

        [JsonProperty("recipientRegistrationCityCode")]
        public string RecipientRegistrationCityCode { get; set; }

        [JsonProperty("recipientPostalCode")]
        public string RecipientPostalCode { get; set; }
        [JsonProperty("recipientGender")]
        public string RecipientGender { get; set; }

        [JsonProperty("recipientIdNumber")]
        public string RecipientIdNumber { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }

        [JsonProperty("serialNumber")]
        public string SerialNumber { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("currentAmount")]
        public string CurrentAmount { get; set; }
    }
}
