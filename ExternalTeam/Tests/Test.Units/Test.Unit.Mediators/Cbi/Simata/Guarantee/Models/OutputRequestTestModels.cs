using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.Guarantee.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("guaranteeType")]
        public string GuaranteeType { get; set; }

        [JsonProperty("guaranteeNN")]
        public string GuaranteeNN { get; set; }

        [JsonProperty("guaranteeSanaCode")]
        public string GuaranteeSanaCode { get; set; }

        [JsonProperty("guaranteeCellphone")]
        public long GuaranteeCellphone { get; set; }

        [JsonProperty("guaranteeFullName")]
        public string GuaranteeFullName { get; set; }

        [JsonProperty("guaranteeAccountNumber")]
        public string GuaranteeAccountNumber { get; set; }

        [JsonProperty("guaranteeAddress")]
        public string GuaranteeAddress { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestTest()
            {
                GuaranteeType = inputRequest.GuaranteeType,
                GuaranteeNN = inputRequest.GuaranteeNN,
                GuaranteeSanaCode = inputRequest.GuaranteeSanaCode,
                GuaranteeCellphone = inputRequest.GuaranteeCellphone,
                GuaranteeFullName = inputRequest.GuaranteeFullName,
                GuaranteeAccountNumber = inputRequest.GuaranteeAccountNumber,
                GuaranteeAddress = inputRequest.GuaranteeAddress,
                Description = inputRequest.Description,
                NationalNumber = inputRequest.NationalNumber,
                PromissoryId = inputRequest.PromissoryId
            };
        }
    }
}
