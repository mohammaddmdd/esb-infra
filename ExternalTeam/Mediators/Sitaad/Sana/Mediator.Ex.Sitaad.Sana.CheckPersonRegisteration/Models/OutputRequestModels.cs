using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalityCod")]
        public string NationalityCode { get; set; }

        [JsonProperty("personTyp")]              
        public int PersonType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if(inputRequest is null)
                return null;

            return new OutputRequest()
            { 
                NationalityCode = inputRequest.NationalityCode,
                PersonType = inputRequest.PersonType
            };
        }
    }
}
