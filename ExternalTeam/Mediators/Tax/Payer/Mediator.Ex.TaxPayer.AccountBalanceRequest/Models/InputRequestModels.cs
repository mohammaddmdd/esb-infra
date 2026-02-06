using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Models
{
    public class InputRequest
    {
        [JsonProperty("customerId")]
        public string CustomerId { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        public void Validate()
        {                        
            if (string.IsNullOrWhiteSpace(CustomerId) && string.IsNullOrWhiteSpace(Iban))                                          
                throw new MediatorException("InvalidInputParameters", 1007);            
            else if (!string.IsNullOrWhiteSpace(CustomerId) && !string.IsNullOrWhiteSpace(Iban))
                throw new MediatorException("InvalidInputParameters", 1009);

            if (!string.IsNullOrWhiteSpace(CustomerId) && (CustomerId.Length < 5 || CustomerId.Length > 12))
                throw new MediatorException("InvalidInputParameters", 1008);
            
            if (!string.IsNullOrWhiteSpace(Iban) && (Iban.Length != 26 || Iban.Substring(0, 2) != "IR" || !Regex.IsMatch(Iban.Substring(Iban.Length - 24), @"^\d+$")))
                throw new MediatorException("InvalidInputParameters", 1006);                        
        }
    }
}

