using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.MyPromissoryInquiry.Models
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
        public long Page { get; set; }

        [JsonProperty("size")]
        public long Size { get; set; }
        
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest()
            {                
                TerminalId = inputRequest.TerminalId,
                Page = inputRequest.Page,
                Size = inputRequest.Size,
                NationalNumber = inputRequest.NationalNumber,
                Role = inputRequest.Role
            };
        }
    }
}
