using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevokeInquiry.Models.SubModels
{
    public class ResultDetailResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("typeTitle")]
        public string TypeTitle { get; set; }

        [JsonProperty("usedDateFa")]
        public string UsedDateFa { get; set; }

        [JsonProperty("usedNationalID")]
        public string UsedNationalId { get; set; }

        [JsonProperty("stampSerial")]
        public string StampSerial { get; set; }
    }

    public class ResultDetailResult
    {
        public string ErrorCode { get; set; }

        public string Description { get; set; }

        public string TypeTitle { get; set; }

        public string UsedDateFa { get; set; }

        public string UsedNationalId { get; set; }

        public string StampSerial { get; set; }

        public static ResultDetailResult Set(ResultDetailResponse response)
        {
            if (response is null)
                return null;

            return new ResultDetailResult
            {
                ErrorCode = response.ErrorCode,
                TypeTitle = response.TypeTitle,
                UsedDateFa = response.UsedDateFa,
                StampSerial = response.StampSerial,
                Description = response.Description,
                UsedNationalId = response.UsedNationalId,
            };
        }
    }
}
