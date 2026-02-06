using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.FetchDocument.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("docType")]
        public string DocType { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("number")]
        public long Number { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input is null)
                return null;
            return new OutputRequest
            { 
                NationalNumber = input.NationalNumber,
                PromissoryId = input.PromissoryId,
                DocType = input.DocType,
                Number = input.Number,
            };
        }

    }
}
