using Newtonsoft.Json;

namespace Mediator.Ex.Samsonite.InquiryIban.Models
{
    public class OutputRequest
    {
        [JsonProperty("iban")]
        public string Iban { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest()
            {
                Iban = inputRequest.Iban,
            };
        }
    }
}
