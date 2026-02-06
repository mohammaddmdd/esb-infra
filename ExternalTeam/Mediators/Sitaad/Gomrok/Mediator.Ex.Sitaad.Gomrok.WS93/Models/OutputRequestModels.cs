using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Gomrok.WS93.Models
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
        public string GuaranteeAmount { get; set; }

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
                GuaranteeAmount = input.GuaranteeAmount.ToSafeString()
            };
        }
    }
}
