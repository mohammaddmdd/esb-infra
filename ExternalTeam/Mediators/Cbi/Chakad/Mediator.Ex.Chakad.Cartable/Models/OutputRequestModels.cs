using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.Cartable.Models
{
    public class OutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }


        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                ShahabId = inputRequest.ShahabId,
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType,
            };
        }
    }
}
