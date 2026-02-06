using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PublishRequestInfo.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            { 
                NationalNumber = inputRequest.NationalNumber
            };
        }
    }
}
