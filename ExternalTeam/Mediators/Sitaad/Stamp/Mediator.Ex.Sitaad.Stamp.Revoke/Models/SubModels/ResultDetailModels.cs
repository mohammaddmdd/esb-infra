using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.Revoke.Models.SubModels
{
    public class ResultDetailResponse
    {
        [JsonProperty("stampSerial")]
        public string StampSerial { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class ResultDetailResult
    {
        public string StampSerial { get; set; }

        public string ErrorCode { get; set; }

        public string Description { get; set; }

        public static ResultDetailResult Set(ResultDetailResponse response)
        {
            if (response is null)
                return null;

            return new ResultDetailResult
            {
                StampSerial = response.StampSerial,
                ErrorCode = response.ErrorCode,
                Description = response.Description,
            };
        }
    }
}
