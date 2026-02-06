using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.PublishRequestPromissory.Models
{
    public class OutputRequest
    {
        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }

        [JsonProperty("issuerCellphone")]
        public long IssuerCellphone { get; set; }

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

        [JsonProperty("recipientSanaCode")]
        public string RecipientSanaCode { get; set; }

        [JsonProperty("recipientCellphone")]
        public long RecipientCellphone { get; set; }

        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        [JsonProperty("recipientAddress")]
        public string RecipientAddress { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        public static OutputRequest Create(InputRequest request)
        {
            if (request == null)
                return null;

            return new OutputRequest()
            {
                Amount = request.Amount,
                Description = request.Description,
                DueDate = request.DueDate,
                IssuerAccountNumber = request.IssuerAccountNumber,
                IssuerAddress = request.IssuerAddress,
                IssuerCellphone = request.IssuerCellphone,
                IssuerFullName = request.IssuerFullName,
                IssuerNN = request.IssuerNN,
                IssuerPostalCode = request.IssuerPostalCode,
                IssuerSanaCode = request.IssuerSanaCode,
                IssuerType = request.IssuerType,
                RecipientAddress = request.RecipientAddress,
                RecipientCellphone = request.RecipientCellphone,
                RecipientFullName = request.RecipientFullName,
                RecipientNN = request.RecipientNN,
                RecipientSanaCode = request.RecipientSanaCode,
                RecipientType = request.RecipientType
            };
        }
    }
}
