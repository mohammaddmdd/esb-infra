using Newtonsoft.Json;

namespace Mediator.Pichak.InquiryTransfer.Models
{
    public class OutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }


        [JsonProperty("sayadId")]
        public string SayadId { get; set; }


        [JsonProperty("idCode")]
        public string IdCode { get; set; }


        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OutputRequest CreateRequestModel(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;


            return new OutputRequest
            {
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType,
                SayadId = inputRequest.SayadId,
                ShahabId = inputRequest.ShahabId
            };
        }
    }
}
