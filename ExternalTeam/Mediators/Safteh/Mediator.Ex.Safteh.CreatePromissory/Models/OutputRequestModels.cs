using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Safteh.CreatePromissory.Models
{
    public class OutputRequest
    {
        [JsonProperty("recipient_national_number")]
        public string RecipientNationalNumber { get; set; }

        [JsonProperty("recipient_fullname")]
        public string RecipientFullName { get; set; }

        [JsonProperty("recipient_cellphone")]
        public string RecipientCellPhone { get; set; }

        [JsonProperty("recipient_address")]
        public string RecipientAddress { get; set; }

        [JsonProperty("recipient_type")]
        public string RecipientType { get; set; }

        [JsonProperty("issuer_national_number")]
        public string IssuerNationalNumber { get; set; }

        [JsonProperty("issuer_fullname")]
        public string IssuerFullName { get; set; }

        [JsonProperty("issuer_account_number")]
        public string IssuerAccountNumber { get; set; }

        [JsonProperty("issuer_cellphone")]
        public string IssuerCellPhone { get; set; }

        [JsonProperty("issuer_address")]
        public string IssuerAddress { get; set; }

        [JsonProperty("issuer_postal_code")]
        public string IssuerPostalCode { get; set; }

        [JsonProperty("issuer_type")]
        public string IssuerType { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("due_date")]
        public string DueDate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }        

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
                IssuerCellPhone = inputRequest.IssuerCellPhone.ToSafeString(),
                IssuerFullName = inputRequest.IssuerFullName,
                IssuerNationalNumber = inputRequest.IssuerNationalNumber,
                IssuerPostalCode = inputRequest.IssuerPostalCode,
                IssuerType = inputRequest.IssuerType,
                RecipientAddress = inputRequest.RecipientAddress,
                RecipientCellPhone = inputRequest.RecipientCellPhone.ToSafeString(),
                RecipientFullName = inputRequest.RecipientFullName,
                RecipientNationalNumber = inputRequest.RecipientNationalNumber,
                RecipientType = inputRequest.RecipientType                
            };
        }
    }
}