using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Gomrok.WS99.Models
{
    public class OutputRequest
    {
        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        [JsonProperty("expirationDate")]
        public string ExpirationDate { get; set; }

        [JsonProperty("payeeAccountNumber")]
        public string PayeeAccountNumber { get; set; }

        [JsonProperty("goodsOwnerNationalNo")]
        public string GoodsOwnerNationalNo { get; set; }

        [JsonProperty("totalAmount")]
        public string TotalAmount { get; set; }

        [JsonProperty("uniqueSEPAMNumber")]
        public string UniqueSEPAMNumber { get; set; }

        [JsonProperty("issuingBankGuaranteeSerialNumber")]
        public string IssuingBankGuaranteeSerialNumber { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;

            return new OutputRequest
            {
                BankGuaranteeNo = input.BankGuaranteeNo,
                ExpirationDate = input.ExpirationDate,
                PayeeAccountNumber = input.PayeeAccountNumber,
                GoodsOwnerNationalNo = input.GoodsOwnerNationalNo,
                TotalAmount = input.TotalAmount.ToSafeString(),
                UniqueSEPAMNumber = input.UniqueSEPAMNumber,
                IssuingBankGuaranteeSerialNumber = input.IssuingBankGuaranteeSerialNumber
            };
        }
    }
}
