namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models.SubModels
{
    using Newtonsoft.Json;

    public class GuaranteeInfo
    {
        [JsonProperty("guaranteeType")]
        public string GuaranteeType { get; set; }

        [JsonProperty("guaranteeNN")]
        public string GuaranteeNN { get; set; }

        [JsonProperty("guaranteeCellphone")]
        public string GuaranteeCellphone { get; set; }

        [JsonProperty("guaranteeAccountNumber")]
        public string GuaranteeAccountNumber { get; set; }

        [JsonProperty("guaranteeFullName")]
        public string GuaranteeFullName { get; set; }

        [JsonProperty("guaranteeAdress")]
        public string GuaranteeAdress { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }
    }
    public class GuaranteeInfoResult
    {
        public string GuaranteeType { get; set; }

        public string GuaranteeNN { get; set; }

        public string GuaranteeCellphone { get; set; }

        public string GuaranteeAccountNumber { get; set; }

        public string GuaranteeFullName { get; set; }

        public string GuaranteeAdress { get; set; }

        public string Description { get; set; }

        public string PaymentPlace { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public static GuaranteeInfoResult Create(GuaranteeInfo guaranteeInfo)
        {
            if (guaranteeInfo == null) return null;

            return new GuaranteeInfoResult
            {
                CreationDate = guaranteeInfo.CreationDate,
                CreationTime = guaranteeInfo.CreationTime,
                Description = guaranteeInfo.Description,
                GuaranteeAccountNumber = guaranteeInfo.GuaranteeAccountNumber,
                GuaranteeAdress = guaranteeInfo.GuaranteeAdress,
                GuaranteeCellphone = guaranteeInfo.GuaranteeCellphone,
                GuaranteeFullName = guaranteeInfo.GuaranteeFullName,
                GuaranteeNN = guaranteeInfo.GuaranteeNN,
                GuaranteeType = guaranteeInfo.GuaranteeType,
                PaymentPlace = guaranteeInfo.PaymentPlace
            };
        }

    }
}
