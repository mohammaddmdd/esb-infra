using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("economicNo")]
        public string EconomicNo { get; set; }

        [JsonProperty("nationalID", NullValueHandling = NullValueHandling.Ignore)]
        public string NationalId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {

            if (inputRequest is null) return null;

            return new OutputRequest
            {
                EconomicNo = inputRequest.EconomicNo,
                NationalId = !string.IsNullOrWhiteSpace(inputRequest.NationalId) ? inputRequest.NationalId : null
            };
        }
    }
}
