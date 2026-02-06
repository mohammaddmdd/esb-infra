using Newtonsoft.Json;

namespace Test.Unit.Mediators.Sso.Models.SubModels
{
    public class ErrorMessageTest
    {
        [JsonProperty("time")]
        public string Time { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
