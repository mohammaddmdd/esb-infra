using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels
{
    public class ResponseResultTest
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }
    }
}
