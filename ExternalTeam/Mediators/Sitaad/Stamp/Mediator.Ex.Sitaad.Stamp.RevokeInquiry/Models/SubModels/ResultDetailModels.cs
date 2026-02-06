using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.RevokeInquiry.Models.SubModels
{
    public class ResultDetailResponse
    {
        [JsonProperty("typeTitle")]
        public string TypeTitle { get; set; }

        [JsonProperty("usedDateFa")]
        public string UsedDateFa { get; set; }

        [JsonProperty("requestNationalID")]
        public string RequestNationalId { get; set; }

        [JsonProperty("usedNationalID")]
        public string UsedNationalId { get; set; }

        [JsonProperty("stampSerial")]
        public string StampSerial { get; set; }

        [JsonProperty("contractNumber")]
        public string ContractNumber { get; set; }

    }

    public class ResultDetailResult
    {
        public string TypeTitle { get; set; }

        public string UsedDateFa { get; set; }

        public string RequestNationalId { get; set; }

        public string UsedNationalId { get; set; }

        public string StampSerial { get; set; }

        public string ContractNumber { get; set; }

        public static ResultDetailResult Set(ResultDetailResponse response)
        { 
            if(response is null)
                return null;

            return new ResultDetailResult
            {
                TypeTitle = response.TypeTitle,
                UsedDateFa = response.UsedDateFa,
                RequestNationalId = response.RequestNationalId,
                UsedNationalId = response.UsedNationalId,
                StampSerial = response.StampSerial,
                ContractNumber = response.ContractNumber              
            };
        }
    }
}
