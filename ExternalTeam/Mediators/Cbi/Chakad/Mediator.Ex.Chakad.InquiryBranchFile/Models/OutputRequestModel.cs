
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models
{
    public class OutputRequest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public string IdType { get; set; }


        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                IdCode = inputRequest.IdCode,
                IdType = inputRequest.IdType.ToString(),
                SayadId = inputRequest.SayadId,
                ShahabId = inputRequest.ShahabId
            };
        }

    }
}
