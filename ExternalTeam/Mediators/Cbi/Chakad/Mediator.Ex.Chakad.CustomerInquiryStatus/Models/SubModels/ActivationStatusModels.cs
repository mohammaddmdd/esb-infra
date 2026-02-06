using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.CustomerInquiryStatus.Models.SubModels
{
    public class ActivationStatusResponse
    {
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }
        [JsonProperty("idCode")]
        public string IdCode { get; set; }
        [JsonProperty("idType")]
        public int? IdType { get; set; }
    }

    public class ActivationStatusResult
    {
        public string Status { get; set; }
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int? IdType { get; set; }

        public static ActivationStatusResult Set(ActivationStatusResponse response)
        {
            if (response == null) return null;

            return new ActivationStatusResult
            {
                Status=response.Status,
                ShahabId=response.ShahabId,
                IdCode=response.IdCode,
                IdType=response.IdType
            };
        }
    }
}
