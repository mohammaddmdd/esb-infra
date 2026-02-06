using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Military.GetLastConscriptStatusV3.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null )
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                BirthDate = inputRequest.BirthDate,
            };
        }
    }
}
