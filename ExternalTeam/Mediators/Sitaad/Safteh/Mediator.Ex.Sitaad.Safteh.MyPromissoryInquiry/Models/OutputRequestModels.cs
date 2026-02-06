using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("terminalId")]
        public string TerminalId { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("size")]
        public int Size { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                NationalNumber = input.NationalNumber,
                Role = input.Role,
                TerminalId = input.TerminalId,
                Page = input.Page,
                Size = input.Size
            };
        }
    }
}