using Newtonsoft.Json;

namespace Mediator.Ex.Sana.CheckPersonRegisteration.Models
{
    public class OutputRequest
    {
        [JsonProperty("personType")]
        public int PersonType { get; set; }

        [JsonProperty("nationalityCode")]
        public string NationalityCode { get; set; }        

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                PersonType = inputRequest.PersonType,
                NationalityCode = inputRequest.NationalityCode,
            };
        }
    }
}
