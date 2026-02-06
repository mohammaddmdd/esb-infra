using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PublishRequestInfo.Models.SubModels
{
    public class RequestDtoResponse
    {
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
        
        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }
        
        [JsonProperty("recipientNN")]
        public string RecipientNationalNumber { get; set; }
        
        [JsonProperty("recipientCellphone")]
        public string RecipientCellphone { get; set; }
        
        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }
        
        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }
        
        [JsonProperty("amount")]
        public long? Amount { get; set; }
        
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }
        
        [JsonProperty("description")]
        public string Description { get; set; }
        
        [JsonProperty("transferable")]
        public bool? Transferable { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [JsonProperty("EnClientName")]
        public string EnClientName { get; set; }
    }


    public class RequestDtoResult
    {
        public string IssuerType { get; set; }

        public string IssuerNationalNumber { get; set; }

        public bool? IssuerSanaCheck { get; set; }

        public string IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string IssuerPostalCode { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNationalNumber { get; set; }

        public string RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string PaymentPlace { get; set; }

        public long? Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public bool? Transferable { get; set; }

        public string ClientName { get; set; }

        public string EnClientName { get; set; }

        public static RequestDtoResult Create (RequestDtoResponse requestDto)
        {
            if(requestDto is null)
                return null;
            return new RequestDtoResult
            {
                Amount = requestDto.Amount,
                DueDate = requestDto.DueDate,
                ClientName = requestDto.ClientName,
                IssuerType = requestDto.IssuerType,
                Description = requestDto.Description,
                Transferable = requestDto.Transferable,
                EnClientName = requestDto.EnClientName,
                PaymentPlace = requestDto.PaymentPlace,
                IssuerAddress = requestDto.IssuerAddress,
                RecipientType = requestDto.RecipientType,
                IssuerFullName = requestDto.IssuerFullName,
                IssuerCellphone = requestDto.IssuerCellphone,
                IssuerSanaCheck = requestDto.IssuerSanaCheck,
                IssuerPostalCode = requestDto.IssuerPostalCode,
                RecipientFullName = requestDto.RecipientFullName,   
                RecipientCellphone = requestDto.RecipientCellphone,
                IssuerAccountNumber = requestDto.IssuerAccountNumber,
                IssuerNationalNumber = requestDto.IssuerNationalNumber,
                RecipientNationalNumber = requestDto.RecipientNationalNumber,
                
            };
        }
    }
}
