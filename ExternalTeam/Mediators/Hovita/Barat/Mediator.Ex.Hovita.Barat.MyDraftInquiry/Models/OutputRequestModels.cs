using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Hovita.Barat.MyDraftInquiry.Models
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

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                NationalNumber = inputRequest.NationalNumber,
                TerminalId = inputRequest.TerminalId,
                Role = inputRequest.Role,
                Page = inputRequest.Page,
                Size = inputRequest.Size,
            };
        }
    }
}
