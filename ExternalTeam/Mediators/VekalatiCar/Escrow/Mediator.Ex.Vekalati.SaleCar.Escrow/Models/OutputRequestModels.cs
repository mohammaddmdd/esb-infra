
using Newtonsoft.Json;

namespace Mediator.Ex.Vekalati.SaleCar.Escrow.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("price")]
        public long? price { get; set; }

        [JsonProperty("declaredAt")]
        public string DeclaredAt { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("shebaNumber")]
        public string ShebaNumber { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input is null)
                return null;
            return new OutputRequest
            {
                NationalCode = input.NationalCode,
                price = input.price,
                DeclaredAt = input.DateTime,
                AccountNumber = input.AccountNumber,
                ShebaNumber=input.ShebaNumber,
                Mobile = input.Mobile,
                Status = input.Status,
            };

        }
    }
}
