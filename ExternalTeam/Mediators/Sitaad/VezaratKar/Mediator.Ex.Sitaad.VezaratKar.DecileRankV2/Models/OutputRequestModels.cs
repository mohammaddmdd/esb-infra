using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.VezaratKar.DecileRankV2.Models
{
    public class OutputRequest
    {
        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode
            };
        }
    }
}