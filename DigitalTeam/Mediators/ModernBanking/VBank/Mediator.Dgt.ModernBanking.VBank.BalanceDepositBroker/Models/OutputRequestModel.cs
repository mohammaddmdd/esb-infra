using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.BalanceDepositBroker.Models
{
    internal class OutputRequest
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                DepositNumber = data.DepositNumber,
                Iban = data.Iban,
                UniqueNumber = data.UniqueNumber,
                NationalCode = data.NationalCode
            };
        }
    }
}
