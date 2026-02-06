using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.Fetch.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("docType")]
        public string DocType { get; set; }

        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestTest()
            {
                PromissoryId = inputRequest.PromissoryId,
                DocType = inputRequest.DocType,
                NationalNumber = inputRequest.NationalNumber,
            };
        }
    }
}
