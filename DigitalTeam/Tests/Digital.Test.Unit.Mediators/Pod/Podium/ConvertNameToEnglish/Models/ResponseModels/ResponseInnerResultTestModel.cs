using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels
{
    public class ResponseInnerResultTest
    {
        [JsonProperty("ErrorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("ErrorParameter")]
        public string ErrorParameter { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("PaidCall")]
        public bool? PaidCall { get; set; }

        [JsonProperty("MessageAi")]
        public string MessageAi { get; set; }

        [JsonProperty("Tracker")]
        public string Tracker { get; set; }

        [JsonProperty("FirstName")]
        public string FirstName { get; set; }

        [JsonProperty("LastName")]
        public string LastName { get; set; }

        [JsonProperty("Pishvand")]
        public string Pishvand { get; set; }

        [JsonProperty("Pasvand")]
        public string Pasvand { get; set; }
    }
}
