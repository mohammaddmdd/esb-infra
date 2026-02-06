// Models/OutputRequest.cs
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS98.Models
{
    public class OutputRequest
    {
        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        [JsonProperty("Date")]
        public string Date { get; set; }

        [JsonProperty("Houre")]
        public string Houre { get; set; }

        [JsonProperty("Minute")]
        public string Minute { get; set; }

        [JsonProperty("Second")]
        public string Second { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                BankGuaranteeNo = input.BankGuaranteeNo,
                Date = input.Date,
                Houre = input.Houre,
                Minute = input.Minute,
                Second = input.Second
            };
        }
    }
}
