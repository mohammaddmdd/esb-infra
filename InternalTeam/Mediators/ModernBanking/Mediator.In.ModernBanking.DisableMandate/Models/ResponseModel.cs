
using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.DisableMandate.Models
{
    public class ResponseModel
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }

        [JsonProperty("newRecordVersion")]
        public string NewRecordVersion { get; set; }
    }

    public class ErrorResponseModel
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
        
        [JsonProperty("errors")]
        public Errors Errors { get; set; }
    }
    public class Errors
    {
        public string[] UniqueNumber { get; set; }
        public string[] RecordVersion { get; set; }
    }
}