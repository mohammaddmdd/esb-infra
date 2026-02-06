using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.PublishSepamRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("paymentId")]
        public long PaymentId { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("issuerSanaCheck")]
        public bool IssuerSanaCheck { get; set; }

        [JsonProperty("issuerCellphone")]
        public string IssuerCellphone { get; set; }

        [JsonProperty("issuerFullName")]
        public string IssuerFullName { get; set; }

        [JsonProperty("issuerAccountNumber")]
        public string IssuerAccountNumber { get; set; }

        [JsonProperty("issuerAddress")]
        public string IssuerAddress { get; set; }

        [JsonProperty("issuerPostalCode")]
        public string IssuerPostalCode { get; set; }

        [JsonProperty("issuerDescription")]
        public string IssuerDescription { get; set; }

        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }

        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        [JsonProperty("recipientAddress")]
        public string RecipientAddress { get; set; }

        [JsonProperty("recipientSanaCheck")]
        public bool? RecipientSanaCheck { get; set; }

        [JsonProperty("recipientAccountNumber")]
        public string RecipientAccountNumber { get; set; }

        [JsonProperty("ownerCellphone")]
        public string OwnerCellphone { get; set; }

        [JsonProperty("ownerFullName")]
        public string OwnerFullName { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("transferable")]
        public bool? Transferable { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                DueDate = inputRequest.DueDate,
                IssuerAccountNumber = inputRequest.IssuerAccountNumber,
                IssuerAddress = inputRequest.IssuerAddress,
                IssuerCellphone = inputRequest.IssuerCellphone,
                IssuerDescription = inputRequest.IssuerDescription,
                IssuerFullName = inputRequest.IssuerFullName,
                IssuerPostalCode = inputRequest.IssuerPostalCode,
                IssuerSanaCheck = inputRequest.IssuerSanaCheck,
                OwnerCellphone = inputRequest.OwnerCellphone,
                OwnerFullName = inputRequest.OwnerFullName,
                PaymentId = inputRequest.PaymentId,
                PaymentPlace = inputRequest.PaymentPlace,
                RecipientAccountNumber = inputRequest.RecipientAccountNumber,
                RecipientAddress = inputRequest.RecipientAddress,
                RecipientCellphone = inputRequest.RecipientCellphone,
                RecipientFullName = inputRequest.RecipientFullName,
                RecipientSanaCheck = inputRequest.RecipientSanaCheck,
                Transferable = inputRequest.Transferable,
                RequestId = inputRequest.RequestId
            };
        }
    }
}
