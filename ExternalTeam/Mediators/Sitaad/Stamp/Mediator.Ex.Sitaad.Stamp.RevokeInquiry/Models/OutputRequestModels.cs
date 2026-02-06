using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.RevokeInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("usedNationalID")]
        public string UsedNationalId { get; set; }

        [JsonProperty("contractNumber")]
        public string ContractNumber { get; set; }
        
        [JsonProperty("stampSerial")]
        public string StampSerial { get; set; }

        [JsonProperty("accessId")]
        public string AccessId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string accessId)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                UsedNationalId = inputRequest.UsedNationalId,
                ContractNumber = inputRequest.ContractNumber,
                StampSerial = inputRequest.StampSerial,
                AccessId = accessId
            };
        }
    }
}
