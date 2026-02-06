using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.Cartable.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }

        public static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequestTest
            {
                ShahabId = inputRequest.ShahabId,
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType,
                RequestDate = inputRequest.RequestDate,
            };
        }
    }
}
