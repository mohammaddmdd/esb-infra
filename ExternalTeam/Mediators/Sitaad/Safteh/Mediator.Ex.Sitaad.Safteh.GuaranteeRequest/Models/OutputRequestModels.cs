using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GuaranteeRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("guaranteeType")]
        public string GuaranteeType { get; set; }

        [JsonProperty("guaranteeNN")]
        public string GuaranteeNN { get; set; }

        [JsonProperty("guaranteeSanaCheck")]
        public bool GuaranteeSanaCheck { get; set; }

        [JsonProperty("guaranteeCellphone")]
        public string GuaranteeCellphone { get; set; }

        [JsonProperty("guaranteeAccountNumber")]
        public string GuaranteeAccountNumber { get; set; }

        [JsonProperty("guaranteeFullName")]
        public string GuaranteeFullName { get; set; }

        [JsonProperty("guaranteeAddress")]
        public string GuaranteeAddress { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                GuaranteeType = input.GuaranteeType,
                GuaranteeNN = input.GuaranteeNN,
                GuaranteeSanaCheck = input.GuaranteeSanaCheck,
                GuaranteeCellphone = input.GuaranteeCellphone,
                GuaranteeAccountNumber = input.GuaranteeAccountNumber,
                GuaranteeFullName = input.GuaranteeFullName,
                GuaranteeAddress = input.GuaranteeAddress,
                PaymentPlace = input.PaymentPlace,
                Description = input.Description,
                NationalNumber = input.NationalNumber,
                PromissoryId = input.PromissoryId
            };
        }
    }
}