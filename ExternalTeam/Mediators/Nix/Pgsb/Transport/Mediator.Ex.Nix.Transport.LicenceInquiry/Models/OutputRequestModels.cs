using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Transport.LicenceInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("request_number")]
        public string RequestNumber { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest() { RequestNumber = inputRequest.RequestNumber, Code = inputRequest.Code };
        }
    }
}
