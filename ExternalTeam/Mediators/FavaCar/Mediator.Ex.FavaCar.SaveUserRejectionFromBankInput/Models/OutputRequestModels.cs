using Newtonsoft.Json;

namespace Mediator.Ex.FavaCar.SaveUserRejectionFromBankInput.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalcode")]
        public string Nationalcode { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("price")]
        public long? Price { get; set; }

        [JsonProperty("dateTime")]
        public string DateTime { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("shabaNumber")]
        public string ShabaNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string bankName)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(bankName)) return null;

            return new OutputRequest
            {
                AccountNumber = inputRequest.AccountNumber,
                BankName = bankName,
                DateTime = inputRequest.DateTime,
                Nationalcode = inputRequest.Nationalcode,
                Price = inputRequest.Price,
                ShabaNumber = inputRequest.ShabaNumber
            };
        }
    }
}
