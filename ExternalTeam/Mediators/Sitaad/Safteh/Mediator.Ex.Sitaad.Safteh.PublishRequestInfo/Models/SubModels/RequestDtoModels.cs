using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Models.SubModels
{
    public class RequestDtoResponse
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
    }

    public class RequestDtoResult
    {
        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public bool IssuerSanaCheck { get; set; }

        public string IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string IssuerPostalCode { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string PaymentPlace { get; set; }

        public long Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public bool? Transferable { get; set; }

        public static RequestDtoResult Create(RequestDtoResponse response)
        {
            if (response is null)
                return null;

            return new RequestDtoResult
            {
                Amount = response.Amount,
                DueDate = response.DueDate,
                IssuerNN = response.IssuerNN,
                IssuerType = response.IssuerType,
                RecipientNN = response.RecipientNN,
                Description = response.Description,
                PaymentPlace = response.PaymentPlace,
                Transferable = response.Transferable,
                RecipientType = response.RecipientType,
                IssuerAddress = response.IssuerAddress,
                IssuerFullName = response.IssuerFullName,
                IssuerCellphone = response.IssuerCellphone,
                IssuerSanaCheck = response.IssuerSanaCheck,
                RecipientFullName = response.RecipientFullName,
                RecipientCellphone = response.RecipientCellphone,
                IssuerAccountNumber = response.IssuerAccountNumber,
                IssuerPostalCode = string.IsNullOrWhiteSpace(response.IssuerPostalCode) ? null : response.IssuerPostalCode,
            };
        }

    }
}
