using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Hovita.Barat.EndorsementRequest.Models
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

        //[JsonProperty("recipientAccountNumber")]
        //public string RecipientAccountNumber { get; set; }

        //[JsonProperty("recipientShahabId")]
        //public string RecipientShahabId { get; set; }

        //[JsonProperty("recipientBirthDate")]
        //public string RecipientBirthDate { get; set; }

        //[JsonProperty("recipientRegistrationDate")]
        //public string RecipientRegistrationDate { get; set; }

        //[JsonProperty("recipientIdNumber")]sssss
        //public string RecipientIdNumber { get; set; }

        //[JsonProperty("recipientBirthCityCode")]
        //public int? RecipientBirthCityCode { get; set; }

        //[JsonProperty("recipientRegistrationCityCode")]ٍُإٍي-3861
        //public int? RecipientRegistrationCityCode { get; set; }

        //[JsonProperty("recipientPostalCode")]
        //public string RecipientPostalCode { get; set; }

        //[JsonProperty("recipientGender")]
        //public string RecipientGender { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("draftId")]
        public string DraftId { get; set; }

        [JsonProperty("sepamTransferCode")]
        public long? SepamTransferCode { get; set; }

        [JsonProperty("sepamTransferType")]
        public string SepamTransferType { get; set; }

        [JsonProperty("endorsementSerialnumber")]
        public string EndorsementSerialnumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                DraftId = inputRequest.DraftId,
                Description = inputRequest.Description,
                OwnerAddress = inputRequest.OwnerAddress,
                PaymentPlace = inputRequest.PaymentPlace,
                RecipientType = inputRequest.RecipientType,
                OwnerSanaCheck = inputRequest.OwnerSanaCheck,
                OwnerCellPhone = inputRequest.OwnerCellPhone,
                SepamTransferCode = inputRequest.SepamTransferCode,
                SepamTransferType = inputRequest.SepamTransferType,
                RecipientFullName = inputRequest.RecipientFullName,
                RecipientCellphone = inputRequest.RecipientCellphone,
                OwnerAccountNumber = inputRequest.OwnerAccountNumber,
                OwnerNationalNumber = inputRequest.OwnerNationalNumber,
                RecipientNationalNumber = inputRequest.RecipientNationalNumber,
                EndorsementSerialnumber = inputRequest.EndorsementSerialnumber
            };
        }
    }
}
