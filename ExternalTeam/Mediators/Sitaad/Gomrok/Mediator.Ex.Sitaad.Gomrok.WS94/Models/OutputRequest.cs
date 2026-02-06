// Models/OutputRequest.cs
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS94.Models
{
    public class OutputRequest
    {
        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        [JsonProperty("expirationDate")]
        public string ExpirationDate { get; set; }

        [JsonProperty("payeeAccountNumber")]
        public string PayeeAccountNumber { get; set; }

        [JsonProperty("guarantorNationalNo")]
        public string GuarantorNationalNo { get; set; }

        [JsonProperty("guaranteeAmount")]
        public double GuaranteeAmount { get; set; }

        [JsonProperty("uniqueSEPAMNumber")]
        public string UniqueSEPAMNumber { get; set; }

        [JsonProperty("issuingBankGuaranteeSerialNumber")]
        public string IssuingBankGuaranteeSerialNumber { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) 
                return null;

            return new OutputRequest
            {
                BankGuaranteeNo = input.BankGuaranteeNo,
                ExpirationDate = input.ExpirationDate,
                PayeeAccountNumber = input.PayeeAccountNumber,
                GuarantorNationalNo = input.GuarantorNationalNo,
                GuaranteeAmount = input.GuaranteeAmount,
                UniqueSEPAMNumber = input.UniqueSEPAMNumber,
                IssuingBankGuaranteeSerialNumber = input.IssuingBankGuaranteeSerialNumber
            };
        }
    }
}
