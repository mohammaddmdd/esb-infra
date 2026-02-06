using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models.ResponseModels
{
    public class ResponseFinancialLevelSrv
    {
        [JsonProperty("level")]
        public string Level { get; set; }

        [JsonProperty("levelName")]
        public string LevelName { get; set; }

        [JsonProperty("value")]
        public long? Value { get; set; }
    }
}
