using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.Fetch.Models
{
    public class OutputRequest
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("docType")]
        public string DocType { get; set; }

        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }
        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {                               
                PromissoryId = inputRequest.PromissoryId,
                DocType = inputRequest.DocType,
                NationalNumber = inputRequest.NationalNumber,
            };
        }
    }
}
