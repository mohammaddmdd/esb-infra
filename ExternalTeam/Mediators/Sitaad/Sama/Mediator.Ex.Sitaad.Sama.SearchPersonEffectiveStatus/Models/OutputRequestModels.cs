using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sama.SearchPersonEffectiveStatus.Models
{
    public class OutputRequest
    {
        [JsonProperty("NationalityCode")]
        public string NationalityCode { get; set; }

        [JsonProperty("ThePersonEffectiveStatusTypeCode")]
        public string ThePersonEffectiveStatusTypeCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;

            return new OutputRequest
            {
                NationalityCode = inputRequest.NationalityCode,
                ThePersonEffectiveStatusTypeCode = inputRequest.ThePersonEffectiveStatusTypeCode,
            };
        }
    }
}