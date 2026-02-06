using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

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
        public long Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }        

        [JsonProperty("transferable")]
        public bool? Transferable { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                Description = inputRequest.Description,
                DueDate = inputRequest.DueDate,
                IssuerAccountNumber = inputRequest.IssuerAccountNumber,
                IssuerAddress = inputRequest.IssuerAddress,
                IssuerFullName = inputRequest.IssuerFullName,
                IssuerPostalCode = string.IsNullOrWhiteSpace(inputRequest.IssuerPostalCode) ? null : inputRequest.IssuerPostalCode,
                IssuerType = inputRequest.IssuerType,
                RecipientFullName = inputRequest.RecipientFullName,
                RecipientType = inputRequest.RecipientType,
                IssuerCellphone = inputRequest.IssuerCellphone,
                IssuerNN = inputRequest.IssuerNN,
                IssuerSanaCheck = inputRequest.IssuerSanaCheck,
                PaymentPlace = inputRequest.PaymentPlace,
                RecipientCellphone = inputRequest.RecipientCellphone,
                RecipientNN = inputRequest.RecipientNN,
                Transferable = inputRequest.Transferable
            };
        }
    }
}
