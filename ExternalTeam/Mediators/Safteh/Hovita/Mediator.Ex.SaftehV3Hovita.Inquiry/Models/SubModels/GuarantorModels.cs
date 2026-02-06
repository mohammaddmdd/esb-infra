using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.Inquiry.Models.SubModels
{
    public class GuarantorResponse
    {
        [JsonProperty("guaranteeType")]
        public string GuaranteeType { get; set; }

        [JsonProperty("guaranteeNN")]
        public string GuaranteeNN { get; set; }

        [JsonProperty("guaranteeCellPhone")]
        public string GuaranteeCellPhone { get; set; }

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

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }        
    }

    public class GuarantorResult
    {
        public string GuaranteeType { get; set; }

        public string GuaranteeNN { get; set; }

        public string GuaranteeCellPhone { get; set; }

        public string GuaranteeAccountNumber { get; set; }

        public string GuaranteeFullName { get; set; }

        public string GuaranteeAddress { get; set; }

        public string PaymentPlace { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        internal static GuarantorResult Create(GuarantorResponse guarantors)
        {
            if (guarantors is null) return null;

            return new GuarantorResult
            {
                GuaranteeAccountNumber = guarantors.GuaranteeAccountNumber,
                GuaranteeCellPhone = guarantors.GuaranteeCellPhone,
                GuaranteeFullName = guarantors.GuaranteeFullName,
                GuaranteeAddress = guarantors.GuaranteeAddress,
                GuaranteeType = guarantors.GuaranteeType,
                CreationDate = guarantors.CreationDate,
                PaymentPlace = guarantors.PaymentPlace,
                CreationTime = guarantors.CreationTime,
                Description = guarantors.Description,
                GuaranteeNN = guarantors.GuaranteeNN
            };
        }
    }
}
