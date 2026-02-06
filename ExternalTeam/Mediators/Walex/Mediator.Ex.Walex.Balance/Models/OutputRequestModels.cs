using Newtonsoft.Json;

namespace Mediator.Ex.Walex.Balance.Models
{
    public class OutputRequest
    {
        [JsonProperty("identifier")]
        public string Identifier { get; set; }
       
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {               
                Identifier = inputRequest.Identifier                
            };
        }
    }
}
