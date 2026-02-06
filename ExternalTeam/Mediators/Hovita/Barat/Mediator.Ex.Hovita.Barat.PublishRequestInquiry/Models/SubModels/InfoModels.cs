using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.PublishRequestInquiry.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }
        
        [JsonProperty("tpn")]
        public string Tpn { get; set; }
        
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }
        
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }
        
        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }
        
        [JsonProperty("state")]
        public string State { get; set; }
        
        [JsonProperty("transferable")]
        public bool? Transferable { get; set; }
        
        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [JsonProperty("issuerNN")]
        public string IssuerNationalNumber { get; set; }

        [JsonProperty("issuerSanaCheck")]
        public bool? IssuerSanaCheck { get; set; }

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
        
        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }
        
        [JsonProperty("recipientNN")]
        public string RecipientNationalNumber { get; set; }
        
        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }
        
        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }
        
        [JsonProperty("recipientAddress")]
        public string RecipientAddress { get; set; }
        
        [JsonProperty("recipientAccountNumber")]
        public string RecipientAccountNumber { get; set; }
        
        [JsonProperty("recipientPostalCode")]
        public string RecipientPostalCode { get; set; }
        
        [JsonProperty("recipientComment")]
        public string RecipientComment { get; set; }
        
        [JsonProperty("recipientDescription")]
        public string RecipientDescription { get; set; }
        
        [JsonProperty("recipientSanaCheck")]
        public bool? RecipientSanaCheck { get; set; }
        
        [JsonProperty("acceptedAmount")]
        public long? AcceptedAmount { get; set; }
        
        [JsonProperty("sepamCode")]
        public string SepamCode { get; set; }
        
        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }
        
        [JsonProperty("ownerType")]
        public string OwnerType { get; set; }
        
        [JsonProperty("ownerNN")]
        public string OwnerNationalNumber { get; set; }
        
        [JsonProperty("ownerCellphone")]
        public string OwnerCellphone { get; set; }
        
        [JsonProperty("ownerFullName")]
        public string OwnerFullName { get; set; }
        
        [JsonProperty("pdf")]
        public string Pdf { get; set; }

        [JsonProperty("serialNumber")]
        public string SerialNumber { get; set; }
    }
}
